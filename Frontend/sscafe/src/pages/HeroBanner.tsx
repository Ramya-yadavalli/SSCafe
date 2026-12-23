
import { useEffect, useState, type ChangeEvent } from "react";
import { Plus, Pencil, Trash2, X } from "lucide-react";
import "./HeroBanner.css";

// =====================================
// API URL
// =====================================

const API_BASE_URL =
  import.meta.env.VITE_API_BASE_URL ||
  "https://sscafe-api-gateway.onrender.com";

const API_URL = `${API_BASE_URL}/gatewaymenu/HeroBanner`;

// =====================================
// IMAGE URL HELPER
// Supports S3 URLs and old local assets
// =====================================

const assetFiles = import.meta.glob(
  "/src/assets/**/*.{png,jpg,jpeg,webp,gif,svg,avif,bmp}",
  {
    eager: true,
    query: "?url",
    import: "default",
  }
) as Record<string, string>;

const assetMap: Record<string, string> = {};

Object.entries(assetFiles).forEach(([path, url]) => {
  const relativePath = path.replace(/^\/src\/assets\//, "");
  assetMap[relativePath.toLowerCase()] = url;

  const fileName = relativePath.split("/").pop()?.toLowerCase();

  if (fileName) {
    assetMap[fileName] = url;
  }
});

function getImageUrl(fileName: string) {
  if (!fileName) return "";

  if (
    fileName.startsWith("http://") ||
    fileName.startsWith("https://")
  ) {
    return fileName;
  }

  const cleanPath = fileName.replace(/^\/+/, "").replace(/\\/g, "/");

  return (
    assetMap[cleanPath.toLowerCase()] ||
    assetMap[cleanPath.split("/").pop()?.toLowerCase() || ""] ||
    ""
  );
}

// =====================================
// TYPES
// =====================================

interface HeroBannerData {
  id: number;
  title: string;
  description: string;
  bgImagePath: string;
  imagePath1: string;
  imagePath2: string;
  imagePath3: string;
}

interface HeroImageFiles {
  bgImage: File | null;
  image1: File | null;
  image2: File | null;
  image3: File | null;
}

const emptyForm: HeroBannerData = {
  id: 0,
  title: "",
  description: "",
  bgImagePath: "",
  imagePath1: "",
  imagePath2: "",
  imagePath3: "",
};

const emptyImageFiles: HeroImageFiles = {
  bgImage: null,
  image1: null,
  image2: null,
  image3: null,
};

// =====================================
// HERO BANNER COMPONENT
// =====================================

function HeroBanner() {
  const [activeImage, setActiveImage] = useState(0);

  const [heroData, setHeroData] = useState<HeroBannerData | null>(null);

  const [userRole, setUserRole] = useState(
    () => localStorage.getItem("role") || ""
  );

  const [showModal, setShowModal] = useState(false);
  const [editing, setEditing] = useState(false);

  const [formData, setFormData] = useState<HeroBannerData>(emptyForm);

  const [imageFiles, setImageFiles] =
    useState<HeroImageFiles>(emptyImageFiles);

  const [loading, setLoading] = useState(false);
  const [error, setError] = useState("");

  const isAdmin =
    userRole.trim().toLowerCase() === "admin" ||
    userRole.trim().toLowerCase() === "super_admin";

  // =====================================
  // CHECK LOGIN AND LOGOUT
  // =====================================

  useEffect(() => {
    const updateRole = () => {
      setUserRole(localStorage.getItem("role") || "");
    };

    window.addEventListener("authChanged", updateRole);
    window.addEventListener("storage", updateRole);

    return () => {
      window.removeEventListener("authChanged", updateRole);
      window.removeEventListener("storage", updateRole);
    };
  }, []);

  // =====================================
  // FETCH HERO BANNER
  // =====================================

  const fetchHeroBanner = async () => {
    try {
      setError("");

      const token = localStorage.getItem("token");

      const response = await fetch(API_URL, {
        headers: {
          ...(token ? { Authorization: `Bearer ${token}` } : {}),
        },
      });

      if (!response.ok) {
        throw new Error("Failed to fetch Hero Banner");
      }

      const result = await response.json();

      const data = Array.isArray(result)
        ? result[0]
        : result.data
          ? Array.isArray(result.data)
            ? result.data[0]
            : result.data
          : result;

      if (!data) {
        setHeroData(null);
        return;
      }

      setHeroData({
        id: Number(data.Id ?? data.id ?? 0),
        title: data.Title ?? data.title ?? "",
        description: data.Description ?? data.description ?? "",
        bgImagePath: data.BgImagePath ?? data.bgImagePath ?? "",
        imagePath1: data.ImagePath1 ?? data.imagePath1 ?? "",
        imagePath2: data.ImagePath2 ?? data.imagePath2 ?? "",
        imagePath3: data.ImagePath3 ?? data.imagePath3 ?? "",
      });
    } catch (err) {
      console.error("Hero Banner API Error:", err);

      setError(
        err instanceof Error
          ? err.message
          : "Failed to load Hero Banner"
      );
    }
  };

  useEffect(() => {
    fetchHeroBanner();
  }, []);

  // =====================================
  // RESET FORM
  // =====================================

  const resetForm = () => {
    setFormData(emptyForm);
    setImageFiles(emptyImageFiles);
    setError("");
  };

  // =====================================
  // OPEN ADD FORM
  // =====================================

  const handleAdd = () => {
    setEditing(false);
    resetForm();
    setShowModal(true);
  };

  // =====================================
  // OPEN EDIT FORM
  // =====================================

  const handleEdit = () => {
    if (!heroData) return;

    setEditing(true);
    setFormData({ ...heroData });
    setImageFiles(emptyImageFiles);
    setError("");
    setShowModal(true);
  };

  // =====================================
  // CLOSE MODAL
  // =====================================

  const handleClose = () => {
    setShowModal(false);
    resetForm();
  };

  // =====================================
  // HANDLE TEXT INPUT CHANGES
  // =====================================

  const handleChange = (
    e: ChangeEvent<HTMLInputElement | HTMLTextAreaElement>
  ) => {
    setFormData({
      ...formData,
      [e.target.name]: e.target.value,
    });
  };

  // =====================================
  // HANDLE IMAGE FILE SELECTION
  // =====================================

  const handleImageChange = (
    field: keyof HeroImageFiles,
    event: ChangeEvent<HTMLInputElement>
  ) => {
    const file = event.target.files?.[0] ?? null;

    if (file && !file.type.startsWith("image/")) {
      setError("Please select a valid image file.");
      event.target.value = "";
      return;
    }

    setError("");

    setImageFiles((previous) => ({
      ...previous,
      [field]: file,
    }));
  };

  // =====================================
  // POST / PUT HERO BANNER
  // MULTIPART FORMDATA FOR S3
  // =====================================

  const handleSave = async () => {
    if (!formData.title.trim() || !formData.description.trim()) {
      setError("Please enter the title and description.");
      return;
    }

    if (
      !editing &&
      (!imageFiles.bgImage ||
        !imageFiles.image1 ||
        !imageFiles.image2 ||
        !imageFiles.image3)
    ) {
      setError("Please select all four Hero Banner images.");
      return;
    }

    if (editing && !formData.id) {
      setError("Hero Banner ID is missing. Please refresh and try again.");
      return;
    }

    try {
      setLoading(true);
      setError("");

      const token = localStorage.getItem("token");

      const payload = new FormData();

      // IMPORTANT: Send ID for PUT request.
      payload.append("Id", String(editing ? formData.id : 0));

      payload.append("Title", formData.title);
      payload.append("Description", formData.description);

      // Upload selected files.
      // Existing S3 images are retained when no replacement is selected.

      if (imageFiles.bgImage) {
        payload.append("BgImage", imageFiles.bgImage);
      }

      if (imageFiles.image1) {
        payload.append("Image1", imageFiles.image1);
      }

      if (imageFiles.image2) {
        payload.append("Image2", imageFiles.image2);
      }

      if (imageFiles.image3) {
        payload.append("Image3", imageFiles.image3);
      }

      const response = await fetch(
        editing ? `${API_URL}/${formData.id}` : API_URL,
        {
          method: editing ? "PUT" : "POST",
          headers: {
            ...(token ? { Authorization: `Bearer ${token}` } : {}),
          },
          body: payload,
        }
      );

      if (!response.ok) {
        const message = await response.text();
        throw new Error(message || "Unable to save Hero Banner");
      }

      setShowModal(false);
      resetForm();

      await fetchHeroBanner();

      setActiveImage(0);
    } catch (err) {
      console.error("Hero Banner save error:", err);

      setError(
        err instanceof Error
          ? err.message
          : "Something went wrong."
      );
    } finally {
      setLoading(false);
    }
  };

  // =====================================
  // DELETE HERO BANNER
  // =====================================

  const handleDelete = async () => {
    if (!heroData) return;

    if (
      !window.confirm(
        "Are you sure you want to delete this Hero Banner?"
      )
    ) {
      return;
    }

    try {
      const token = localStorage.getItem("token");

      const response = await fetch(`${API_URL}/${heroData.id}`, {
        method: "DELETE",
        headers: {
          ...(token ? { Authorization: `Bearer ${token}` } : {}),
        },
      });

      if (!response.ok) {
        throw new Error("Failed to delete Hero Banner");
      }

      setHeroData(null);
      setActiveImage(0);
    } catch (err) {
      alert(
        err instanceof Error ? err.message : "Delete failed"
      );
    }
  };

  // =====================================
  // IMAGE INPUT FIELD
  // =====================================

  const renderImageInput = (
    label: string,
    field: keyof HeroImageFiles,
    existingImage: string
  ) => {
    const selectedFile = imageFiles[field];

    return (
      <div className="hero-image-upload-field">
        <label>{label}</label>

        <input
          type="file"
          accept="image/*"
          onChange={(event) => handleImageChange(field, event)}
        />

        {selectedFile && (
          <p className="hero-selected-file">
            Selected: {selectedFile.name}
          </p>
        )}

        {!selectedFile && editing && existingImage && (
          <p className="hero-current-image">
            Current S3 image will be retained unless you select a replacement.
          </p>
        )}

        {!selectedFile && !editing && (
          <p className="hero-current-image">
            Please select an image.
          </p>
        )}
      </div>
    );
  };

  // =====================================
  // ADMIN FORM
  // =====================================

  const renderModal = () => (
    <div className="hero-modal-overlay">
      <div className="hero-modal">
        <div className="hero-modal-header">
          <h2>
            {editing ? "Update Hero Banner" : "Add Hero Banner"}
          </h2>

          <button
            className="hero-modal-close"
            onClick={handleClose}
            type="button"
          >
            <X />
          </button>
        </div>

        <div className="hero-form">
          <label>Title</label>

          <input
            name="title"
            value={formData.title}
            onChange={handleChange}
            placeholder="Enter title"
          />

          <label>Description</label>

          <textarea
            name="description"
            value={formData.description}
            onChange={handleChange}
            placeholder="Enter description"
            rows={4}
          />

          <h3 className="hero-upload-heading">
            Hero Banner Images
          </h3>

          {renderImageInput(
            "Background Image",
            "bgImage",
            formData.bgImagePath
          )}

          {renderImageInput(
            "Coffee Image 1",
            "image1",
            formData.imagePath1
          )}

          {renderImageInput(
            "Coffee Image 2",
            "image2",
            formData.imagePath2
          )}

          {renderImageInput(
            "Coffee Image 3",
            "image3",
            formData.imagePath3
          )}

          {error && (
            <p className="hero-form-error">{error}</p>
          )}

          <div className="hero-form-buttons">
            <button
              className="hero-cancel-btn"
              type="button"
              onClick={handleClose}
            >
              Cancel
            </button>

            <button
              className="hero-save-btn"
              type="button"
              onClick={handleSave}
              disabled={loading}
            >
              {loading
                ? "Saving..."
                : editing
                  ? "Update"
                  : "Add"}
            </button>
          </div>
        </div>
      </div>
    </div>
  );

  // =====================================
  // NO EXISTING BANNER
  // =====================================

  if (!heroData) {
    return (
      <>
        {isAdmin && (
          <button
            className="hero-admin-add"
            onClick={handleAdd}
            title="Add Hero Banner"
            type="button"
          >
            <Plus size={22} />
          </button>
        )}

        {showModal && isAdmin && renderModal()}

        {error && !showModal && (
          <p className="hero-form-error">{error}</p>
        )}
      </>
    );
  }

  // =====================================
  // COFFEE IMAGES
  // =====================================

  const coffeeImages = [
    {
      image: getImageUrl(heroData.imagePath1),
      name: "Coffee Image 1",
    },
    {
      image: getImageUrl(heroData.imagePath2),
      name: "Coffee Image 2",
    },
    {
      image: getImageUrl(heroData.imagePath3),
      name: "Coffee Image 3",
    },
  ].filter((coffee) => coffee.image);

  const selectedImageIndex =
    activeImage < coffeeImages.length ? activeImage : 0;

  // =====================================
  // MAIN UI
  // =====================================

  return (
    <section className="hero" id="home">
      <div
        className="hero-background"
        style={{
          backgroundImage: heroData.bgImagePath
            ? `linear-gradient(90deg, rgba(255,255,255,0.94), rgba(255,255,255,0.65)), url("${getImageUrl(heroData.bgImagePath)}")`
            : "none",
        }}
      ></div>

      {isAdmin && (
        <div className="hero-admin-actions">
          <button
            className="hero-edit-icon"
            onClick={handleEdit}
            title="Edit Hero Banner"
            type="button"
          >
            <Pencil size={19} />
          </button>

          <button
            className="hero-delete-icon"
            onClick={handleDelete}
            title="Delete Hero Banner"
            type="button"
          >
            <Trash2 size={19} />
          </button>
        </div>
      )}

      <div className="hero-container">
        <div className="hero-content">
          <h1>{heroData.title}</h1>

          <p>{heroData.description}</p>

          <a href="#menu" className="hero-btn">
            Buy One Now
          </a>
        </div>

        <div className="hero-image-container">
          {coffeeImages.length > 0 && (
            <>
              <img
                src={coffeeImages[selectedImageIndex].image}
                alt={coffeeImages[selectedImageIndex].name}
                className="hero-main-image"
              />

              <div className="hero-image-selectors">
                {coffeeImages.map((coffee, index) => (
                  <button
                    key={index}
                    className={
                      selectedImageIndex === index
                        ? "hero-selector active"
                        : "hero-selector"
                    }
                    onClick={() => setActiveImage(index)}
                    aria-label={`Show ${coffee.name}`}
                    type="button"
                  >
                    <img src={coffee.image} alt="" />
                  </button>
                ))}
              </div>
            </>
          )}
        </div>
      </div>

      {showModal && isAdmin && renderModal()}
    </section>
  );
}

export default HeroBanner;
