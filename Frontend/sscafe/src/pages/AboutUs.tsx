
import { useEffect, useState } from "react";
import {
  Coffee,
  MapPin,
  Truck,
  Pencil,
  Trash2,
  Plus,
  X,
  Save,
  Loader2,
} from "lucide-react";

import "./AboutUs.css";

// API URLs
const ABOUT_API = "https://localhost:5000/gatewaymenu/About";
const ABOUT_FEATURE_API =
  "https://localhost:5000/gatewaymenu/AboutFeature";

// Load images from the existing assets folder
const localImages = import.meta.glob("/src/assets/**/*", {
  eager: true,
  query: "?url",
  import: "default",
}) as Record<string, string>;

// About API response
interface About {
  id: number;
  imagePath?: string;
  userImagePath?: string;
  title?: string;
  heading?: string;
  comment?: string;
  description?: string;
  firstDescription?: string;
  secondDescription?: string;
  description2?: string;
}

// AboutFeature API response
interface AboutFeature {
  id: number;
  aboutId: number;
  imagePath: string;
  title: string;
  description: string;
}

// Feature form
interface FeatureForm {
  aboutId: number;
  imagePath: string;
  title: string;
  description: string;
}

const emptyForm: FeatureForm = {
  aboutId: 1,
  imagePath: "",
  title: "",
  description: "",
};

// Resolve image path from assets or API URL
const getImageUrl = (imagePath?: string) => {
  if (!imagePath) {
    return "https://erickdc7.github.io/coffee-shop-website-design/image/about-img.png";
  }

  if (
    imagePath.startsWith("http://") ||
    imagePath.startsWith("https://") ||
    imagePath.startsWith("data:")
  ) {
    return imagePath;
  }

  const normalizedPath = imagePath
    .replace(/\\/g, "/")
    .replace(/^\/+/, "")
    .toLowerCase();

  const matchedImage = Object.entries(localImages).find(([path]) => {
    const normalizedAssetPath = path
      .replace(/\\/g, "/")
      .replace(/^\/+/, "")
      .toLowerCase();

    return (
      normalizedAssetPath.endsWith(normalizedPath) ||
      normalizedAssetPath.endsWith(
        normalizedPath.replace(/^assets\//, "")
      )
    );
  });

  if (matchedImage) {
    return matchedImage[1];
  }

  return imagePath.startsWith("/")
    ? imagePath
    : `/${imagePath}`;
};

// API headers
const getHeaders = () => {
  const token = localStorage.getItem("token");

  return {
    "Content-Type": "application/json",
    ...(token ? { Authorization: `Bearer ${token}` } : {}),
  };
};

// Choose an icon based on feature title
const getFeatureIcon = (title: string) => {
  const value = title.toLowerCase();

  if (value.includes("branch") || value.includes("location")) {
    return <MapPin size={32} />;
  }

  if (value.includes("delivery") || value.includes("deliver")) {
    return <Truck size={32} />;
  }

  return <Coffee size={32} />;
};

function AboutUs() {
  const [about, setAbout] = useState<About | null>(null);
  const [features, setFeatures] = useState<AboutFeature[]>([]);

  const [loading, setLoading] = useState(true);
  const [error, setError] = useState("");

  const [isAdmin, setIsAdmin] = useState(false);

  const [showForm, setShowForm] = useState(false);
  const [editingId, setEditingId] = useState<number | null>(null);
  const [formData, setFormData] = useState<FeatureForm>(emptyForm);
  const [saving, setSaving] = useState(false);

  // Check admin login
  useEffect(() => {
    const checkAdmin = () => {
      const role = (
        localStorage.getItem("role") || ""
      ).toLowerCase();

      setIsAdmin(
        role === "admin" || role === "super_admin"
      );
    };

    checkAdmin();

    window.addEventListener("storage", checkAdmin);
    window.addEventListener("authChanged", checkAdmin);

    return () => {
      window.removeEventListener("storage", checkAdmin);
      window.removeEventListener("authChanged", checkAdmin);
    };
  }, []);

  // GET About API
  const fetchAbout = async () => {
    try {
      const response = await fetch(ABOUT_API);

      if (!response.ok) {
        throw new Error(
          `About API failed: ${response.status}`
        );
      }

      const result = await response.json();

      // Supports either an object or an array response
      const aboutData = Array.isArray(result)
        ? result[0]
        : result;

      setAbout(aboutData || null);
    } catch (err) {
      console.error("About API error:", err);
      setError(
        err instanceof Error
          ? err.message
          : "Unable to load About details."
      );
    }
  };

  // GET AboutFeature API
  const fetchFeatures = async () => {
    try {
      const response = await fetch(ABOUT_FEATURE_API);

      if (!response.ok) {
        throw new Error(
          `AboutFeature API failed: ${response.status}`
        );
      }

      const result = await response.json();

      setFeatures(Array.isArray(result) ? result : []);
    } catch (err) {
      console.error("AboutFeature API error:", err);
      throw err;
    }
  };

  // Load both APIs
  const loadData = async () => {
    setLoading(true);
    setError("");

    try {
      await Promise.all([
        fetchAbout(),
        fetchFeatures(),
      ]);
    } catch (err) {
      setError(
        err instanceof Error
          ? err.message
          : "Unable to load About features."
      );
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    loadData();
  }, []);

  // Open add form
  const handleAdd = () => {
    setEditingId(null);

    setFormData({
      ...emptyForm,
      aboutId: about?.id || 1,
    });

    setShowForm(true);
  };

  // Open edit form
  const handleEdit = (feature: AboutFeature) => {
    setEditingId(feature.id);

    setFormData({
      aboutId: feature.aboutId,
      imagePath: feature.imagePath,
      title: feature.title,
      description: feature.description,
    });

    setShowForm(true);
  };

  // Form input changes
  const handleChange = (
    e: React.ChangeEvent<HTMLInputElement | HTMLTextAreaElement>
  ) => {
    const { name, value } = e.target;

    setFormData((previous) => ({
      ...previous,
      [name]:
        name === "aboutId" ? Number(value) : value,
    }));
  };

  // ADD / UPDATE AboutFeature
  const handleSave = async (
    e: React.FormEvent<HTMLFormElement>
  ) => {
    e.preventDefault();

    if (
      !formData.title.trim() ||
      !formData.description.trim() ||
      !formData.imagePath.trim()
    ) {
      alert("Please fill all feature details.");
      return;
    }

    setSaving(true);

    try {
      const isEditing = editingId !== null;

      const url = isEditing
        ? `${ABOUT_FEATURE_API}/${editingId}`
        : ABOUT_FEATURE_API;

      const response = await fetch(url, {
        method: isEditing ? "PUT" : "POST",
        headers: getHeaders(),
        body: JSON.stringify(formData),
      });

      if (!response.ok) {
        const message = await response.text();

        throw new Error(
          message || "Unable to save About feature."
        );
      }

      setShowForm(false);
      setEditingId(null);
      setFormData(emptyForm);

      await fetchFeatures();

      alert(
        isEditing
          ? "About feature updated successfully."
          : "About feature added successfully."
      );
    } catch (err) {
      console.error("Save error:", err);

      alert(
        err instanceof Error
          ? err.message
          : "Something went wrong."
      );
    } finally {
      setSaving(false);
    }
  };

  // DELETE AboutFeature
  const handleDelete = async (id: number) => {
    const confirmed = window.confirm(
      "Are you sure you want to delete this feature?"
    );

    if (!confirmed) return;

    try {
      const response = await fetch(
        `${ABOUT_FEATURE_API}/${id}`,
        {
          method: "DELETE",
          headers: getHeaders(),
        }
      );

      if (!response.ok) {
        const message = await response.text();

        throw new Error(
          message || "Unable to delete About feature."
        );
      }

      await fetchFeatures();

      alert("About feature deleted successfully.");
    } catch (err) {
      console.error("Delete error:", err);

      alert(
        err instanceof Error
          ? err.message
          : "Something went wrong."
      );
    }
  };

  if (loading) {
    return (
      <section className="about-section">
        <div style={{ textAlign: "center", padding: "50px" }}>
          <Loader2 className="about-loading-icon" />
          <p>Loading About Us...</p>
        </div>
      </section>
    );
  }

  return (
    <section className="about-section" id="about">

      {/* Section Heading */}
      <div className="about-heading">
        <span>ABOUT US</span>
        <h2>WHY CHOOSE US</h2>
      </div>

      {error && (
        <p
          style={{
            textAlign: "center",
            color: "red",
            marginBottom: "20px",
          }}
        >
          {error}
        </p>
      )}

      {/* Main About Container */}
      <div className="about-container">

        {/* Left Side Image */}
        <div className="about-image">
          <img
            src={getImageUrl(
              about?.imagePath || about?.userImagePath
            )}
            alt={about?.title || about?.heading || "About SSCafe"}
          />
        </div>

        {/* Right Side Content */}
        <div className="about-content">

          <h3>
            {about?.title ||
              about?.heading ||
              "What's Make Our Coffee Special!"}
          </h3>

          <p>
            {about?.firstDescription ||
              about?.description ||
              about?.comment ||
              ""}
          </p>

          {(about?.secondDescription ||
            about?.description2) && (
            <p>
              {about.secondDescription ||
                about.description2}
            </p>
          )}

          <a href="#menu" className="about-btn">
            Read More
          </a>

          {/* Admin Add Feature Button */}
          {isAdmin && (
            <div style={{ marginTop: "20px" }}>
              <button
                type="button"
                onClick={handleAdd}
                style={adminButtonStyle}
              >
                <Plus size={17} />
                Add Feature
              </button>
            </div>
          )}

          {/* Three Dynamic Feature Boxes */}
          <div className="about-features">

            {features.length === 0 ? (
              <p>No About features available.</p>
            ) : (
              features.map((feature) => (
                <div
                  className="about-feature-card"
                  key={feature.id}
                  style={{ position: "relative" }}
                >

                  <div className="about-feature-icon">
                    {getFeatureIcon(feature.title)}
                  </div>

                  <h4>{feature.title}</h4>

                  <p>{feature.description}</p>

                  {/* Admin Update and Delete Icons */}
                  {isAdmin && (
                    <div style={adminActionsStyle}>

                      <button
                        type="button"
                        title="Update feature"
                        onClick={() => handleEdit(feature)}
                        style={editButtonStyle}
                      >
                        <Pencil size={15} />
                      </button>

                      <button
                        type="button"
                        title="Delete feature"
                        onClick={() =>
                          handleDelete(feature.id)
                        }
                        style={deleteButtonStyle}
                      >
                        <Trash2 size={15} />
                      </button>

                    </div>
                  )}

                </div>
              ))
            )}

          </div>
        </div>
      </div>

      {/* ADD / UPDATE FEATURE FORM */}
      {showForm && isAdmin && (
        <div style={modalOverlayStyle}>

          <form
            onSubmit={handleSave}
            style={modalStyle}
          >

            <div style={modalHeaderStyle}>
              <h3>
                {editingId !== null
                  ? "Update About Feature"
                  : "Add About Feature"}
              </h3>

              <button
                type="button"
                onClick={() => setShowForm(false)}
                style={closeButtonStyle}
              >
                <X size={22} />
              </button>
            </div>

            <label style={labelStyle}>
              About ID
            </label>

            <input
              type="number"
              name="aboutId"
              value={formData.aboutId}
              onChange={handleChange}
              required
              style={inputStyle}
            />

            <label style={labelStyle}>
              Image Path
            </label>

            <input
              type="text"
              name="imagePath"
              placeholder="assets/about/coffee.png"
              value={formData.imagePath}
              onChange={handleChange}
              required
              style={inputStyle}
            />

            <label style={labelStyle}>
              Feature Title
            </label>

            <input
              type="text"
              name="title"
              placeholder="Quality Coffee"
              value={formData.title}
              onChange={handleChange}
              required
              style={inputStyle}
            />

            <label style={labelStyle}>
              Description
            </label>

            <textarea
              name="description"
              placeholder="Enter feature description"
              value={formData.description}
              onChange={handleChange}
              required
              rows={4}
              style={inputStyle}
            />

            <button
              type="submit"
              disabled={saving}
              style={saveButtonStyle}
            >
              {saving ? (
                <Loader2 size={17} />
              ) : (
                <Save size={17} />
              )}

              {saving
                ? "Saving..."
                : editingId !== null
                  ? "Update Feature"
                  : "Add Feature"}
            </button>

          </form>
        </div>
      )}

    </section>
  );
}

// Admin button styles
const adminButtonStyle: React.CSSProperties = {
  display: "inline-flex",
  alignItems: "center",
  gap: "7px",
  padding: "9px 16px",
  background: "#443",
  color: "#fff",
  border: "none",
  cursor: "pointer",
  fontFamily: "inherit",
};

const adminActionsStyle: React.CSSProperties = {
  display: "flex",
  justifyContent: "center",
  gap: "8px",
  marginTop: "12px",
};

const editButtonStyle: React.CSSProperties = {
  background: "#b68d58",
  color: "#fff",
  border: "none",
  padding: "7px",
  cursor: "pointer",
  display: "flex",
  alignItems: "center",
  borderRadius: "4px",
};

const deleteButtonStyle: React.CSSProperties = {
  background: "#c0392b",
  color: "#fff",
  border: "none",
  padding: "7px",
  cursor: "pointer",
  display: "flex",
  alignItems: "center",
  borderRadius: "4px",
};

const modalOverlayStyle: React.CSSProperties = {
  position: "fixed",
  inset: 0,
  background: "rgba(0,0,0,0.55)",
  display: "flex",
  alignItems: "center",
  justifyContent: "center",
  zIndex: 9999,
  padding: "15px",
};

const modalStyle: React.CSSProperties = {
  background: "#fff",
  padding: "25px",
  width: "100%",
  maxWidth: "450px",
  maxHeight: "90vh",
  overflowY: "auto",
  borderRadius: "8px",
  display: "flex",
  flexDirection: "column",
  gap: "12px",
};

const modalHeaderStyle: React.CSSProperties = {
  display: "flex",
  justifyContent: "space-between",
  alignItems: "center",
  marginBottom: "10px",
};

const closeButtonStyle: React.CSSProperties = {
  background: "transparent",
  border: "none",
  cursor: "pointer",
};

const labelStyle: React.CSSProperties = {
  fontSize: "13px",
  fontWeight: 600,
  color: "#443",
};

const inputStyle: React.CSSProperties = {
  width: "100%",
  padding: "11px",
  border: "1px solid #ddd",
  outline: "none",
  fontFamily: "inherit",
  fontSize: "14px",
  boxSizing: "border-box",
};

const saveButtonStyle: React.CSSProperties = {
  display: "flex",
  justifyContent: "center",
  alignItems: "center",
  gap: "8px",
  padding: "12px",
  background: "#443",
  color: "#fff",
  border: "none",
  cursor: "pointer",
  marginTop: "10px",
  fontFamily: "inherit",
};

export default AboutUs;
