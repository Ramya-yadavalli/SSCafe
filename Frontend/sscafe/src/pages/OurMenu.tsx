
import React, { useEffect, useState } from "react";
import type { FC, FormEvent, ChangeEvent } from "react";
import { Plus, Pencil, Trash2, X } from "lucide-react";
import "./OurMenu.css";

interface MenuItem {
  id: number;
  image: string;
  name: string;
  description: string;
  price: number;
}

interface MenuForm {
  MenuTitle: string;
  Description: string;
  Price: string;
}

const API_BASE_URL =
  import.meta.env.VITE_API_BASE_URL ||
  "https://sscafe-api-gateway.onrender.com";

const API_URL = `${API_BASE_URL}/gatewaymenu/Menu`;

// =====================================
// IMAGE URL HELPER
// Supports S3 URLs and old local assets
// =====================================

const imageFiles = import.meta.glob(
  "/src/assets/*.{png,jpg,jpeg,webp,svg}",
  {
    eager: true,
    query: "?url",
    import: "default",
  }
) as Record<string, string>;

const getImageUrl = (imagePath: string): string => {
  if (!imagePath) return "/placeholder.png";

  if (
    imagePath.startsWith("http://") ||
    imagePath.startsWith("https://") ||
    imagePath.startsWith("/")
  ) {
    return imagePath;
  }

  const fileName = imagePath.split(/[\\/]/).pop()?.toLowerCase();

  const matchedImage = Object.entries(imageFiles).find(([path]) => {
    return path.split("/").pop()?.toLowerCase() === fileName;
  });

  return matchedImage?.[1] || "/placeholder.png";
};

// =====================================
// EMPTY FORM
// =====================================

const emptyForm: MenuForm = {
  MenuTitle: "",
  Description: "",
  Price: "",
};

// =====================================
// OUR MENU COMPONENT
// =====================================

const OurMenu: FC = () => {
  const [menuItems, setMenuItems] = useState<MenuItem[]>([]);

  const [loading, setLoading] = useState(true);
  const [error, setError] = useState("");

  const [userRole, setUserRole] = useState(
    () => localStorage.getItem("role") || ""
  );

  const [isModalOpen, setIsModalOpen] = useState(false);
  const [editingId, setEditingId] = useState<number | null>(null);

  const [formData, setFormData] = useState<MenuForm>(emptyForm);

  const [imageFile, setImageFile] = useState<File | null>(null);
  const [currentImage, setCurrentImage] = useState("");

  const [saving, setSaving] = useState(false);

  // =====================================
  // ADMIN CHECK
  // =====================================

  const isAdmin =
    userRole.trim().toLowerCase() === "admin" ||
    userRole.trim().toLowerCase() === "super_admin";

  // =====================================
  // UPDATE ROLE AFTER LOGIN / LOGOUT
  // =====================================

  useEffect(() => {
    const updateRole = () => {
      setUserRole(localStorage.getItem("role") || "");
    };

    window.addEventListener("authChanged", updateRole);
    window.addEventListener("storage", updateRole);

    updateRole();

    return () => {
      window.removeEventListener("authChanged", updateRole);
      window.removeEventListener("storage", updateRole);
    };
  }, []);

  // =====================================
  // FETCH MENU ITEMS
  // =====================================

  const fetchMenuItems = async () => {
    try {
      setLoading(true);
      setError("");

      const token = localStorage.getItem("token");

      const response = await fetch(API_URL, {
        method: "GET",
        headers: {
          ...(token ? { Authorization: `Bearer ${token}` } : {}),
        },
      });

      if (!response.ok) {
        throw new Error("Failed to fetch menu items.");
      }

      const result = await response.json();

      const data = result.data ?? result.Data ?? result;

      if (!Array.isArray(data)) {
        throw new Error("Menu API did not return a list.");
      }

      const formattedItems: MenuItem[] = data.map((item: any) => ({
        id:
          item.MenuId ??
          item.menuId ??
          item.id ??
          item.Id,

        image:
          item.ImagePath ??
          item.imagePath ??
          item.image ??
          "",

        name:
          item.MenuTitle ??
          item.menuTitle ??
          item.name ??
          item.Name ??
          "",

        description:
          item.Description ??
          item.description ??
          "",

        price: Number(
          item.Price ??
          item.price ??
          0
        ),
      }));

      setMenuItems(formattedItems);
    } catch (err) {
      console.error("Menu fetch error:", err);

      setError(
        err instanceof Error
          ? err.message
          : "Something went wrong."
      );
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    fetchMenuItems();
  }, []);

  // =====================================
  // OPEN ADD POPUP
  // =====================================

  const handleAdd = () => {
    setEditingId(null);
    setFormData(emptyForm);
    setImageFile(null);
    setCurrentImage("");
    setError("");
    setIsModalOpen(true);
  };

  // =====================================
  // OPEN EDIT POPUP
  // =====================================

  const handleEdit = (item: MenuItem) => {
    setEditingId(item.id);

    setFormData({
      MenuTitle: item.name,
      Description: item.description,
      Price: String(item.price),
    });

    setCurrentImage(item.image);
    setImageFile(null);
    setError("");

    setIsModalOpen(true);
  };

  // =====================================
  // HANDLE TEXT INPUT CHANGES
  // =====================================

  const handleChange = (
    e: ChangeEvent<HTMLInputElement | HTMLTextAreaElement>
  ) => {
    const { name, value } = e.target;

    setFormData((previous) => ({
      ...previous,
      [name]: value,
    }));
  };

  // =====================================
  // HANDLE IMAGE FILE SELECTION
  // =====================================

  const handleImageChange = (
    e: ChangeEvent<HTMLInputElement>
  ) => {
    const file = e.target.files?.[0] ?? null;

    if (file && !file.type.startsWith("image/")) {
      setError("Please select a valid image file.");
      e.target.value = "";
      return;
    }

    setError("");
    setImageFile(file);
  };

  // =====================================
  // ADD / UPDATE MENU ITEM
  // S3 IMAGE UPLOAD USING FORMDATA
  // =====================================

  const handleSubmit = async (e: FormEvent<HTMLFormElement>) => {
    e.preventDefault();

    if (!isAdmin) return;

    if (editingId === null && !imageFile) {
      setError("Please select a menu image.");
      return;
    }

    if (!formData.MenuTitle.trim() || !formData.Description.trim()) {
      setError("Please enter the menu title and description.");
      return;
    }

    if (Number(formData.Price) < 0 || !formData.Price) {
      setError("Please enter a valid price.");
      return;
    }

    try {
      setSaving(true);
      setError("");

      const token = localStorage.getItem("token");

      const isEditing = editingId !== null;

      const payload = new FormData();

// Send menu ID for updates
      payload.append("Id", String(editingId ?? 0));

      payload.append("MenuTitle", formData.MenuTitle);
      payload.append("Description", formData.Description);
      payload.append("Price", formData.Price);

      // Attach selected image
      if (imageFile) {
        payload.append("Image", imageFile);
      }

      const response = await fetch(
        isEditing ? `${API_URL}/${editingId}` : API_URL,
        {
          method: isEditing ? "PUT" : "POST",
          headers: {
            ...(token ? { Authorization: `Bearer ${token}` } : {}),
          },
          body: payload,
        }
      );

      if (!response.ok) {
        const message = await response.text();

        throw new Error(
          message || "Unable to save menu item."
        );
      }

      closeModal();

      await fetchMenuItems();
    } catch (err) {
      console.error("Menu save error:", err);

      setError(
        err instanceof Error
          ? err.message
          : "Unable to save menu item."
      );
    } finally {
      setSaving(false);
    }
  };

  // =====================================
  // DELETE MENU ITEM
  // =====================================

  const handleDelete = async (id: number) => {
    if (!isAdmin) return;

    const confirmed = window.confirm(
      "Are you sure you want to delete this menu item?"
    );

    if (!confirmed) return;

    try {
      const token = localStorage.getItem("token");

      const response = await fetch(`${API_URL}/${id}`, {
        method: "DELETE",
        headers: {
          ...(token ? { Authorization: `Bearer ${token}` } : {}),
        },
      });

      if (!response.ok) {
        throw new Error("Unable to delete menu item.");
      }

      await fetchMenuItems();
    } catch (err) {
      console.error("Menu delete error:", err);

      alert(
        err instanceof Error
          ? err.message
          : "Unable to delete menu item."
      );
    }
  };

  // =====================================
  // CLOSE POPUP
  // =====================================

  const closeModal = () => {
    setIsModalOpen(false);
    setEditingId(null);
    setFormData(emptyForm);
    setImageFile(null);
    setCurrentImage("");
    setError("");
  };

  // =====================================
  // IMAGE PREVIEW
  // =====================================

  const previewImage = imageFile
    ? URL.createObjectURL(imageFile)
    : currentImage
      ? getImageUrl(currentImage)
      : "";

  // =====================================
  // UI
  // =====================================

  return (
    <section className="menu-section" id="menu">

      {/* SECTION HEADING */}

      <div className="menu-heading">

        <span>OUR MENU</span>

        <h2>Popular Menu</h2>

        {/* ADD ICON - ADMIN ONLY */}

        {isAdmin && (
          <button
            type="button"
            className="menu-admin-add"
            onClick={handleAdd}
            title="Add Menu"
          >
            <Plus size={22} />
          </button>
        )}

      </div>

      {/* DYNAMIC MENU ITEMS */}

      <div className="menu-container">

        {loading && (
          <p className="menu-status">
            Loading menu items...
          </p>
        )}

        {!loading && error && !menuItems.length && (
          <p className="menu-status">
            {error}
          </p>
        )}

        {!loading && !error && menuItems.length === 0 && (
          <p className="menu-status">
            No menu items available.
          </p>
        )}

        {!loading &&
          menuItems.map((item) => (
            <div className="menu-card" key={item.id}>

              {/* EXISTING ANIMATED BORDER CORNERS */}

              <span className="menu-corner top-left"></span>
              <span className="menu-corner top-right"></span>
              <span className="menu-corner bottom-left"></span>
              <span className="menu-corner bottom-right"></span>

              {/* EDIT AND DELETE - ADMIN ONLY */}

              {isAdmin && (
                <div className="menu-admin-actions">

                  <button
                    type="button"
                    className="menu-edit-icon"
                    onClick={() => handleEdit(item)}
                    title="Edit Menu"
                  >
                    <Pencil size={16} />
                  </button>

                  <button
                    type="button"
                    className="menu-delete-icon"
                    onClick={() => handleDelete(item.id)}
                    title="Delete Menu"
                  >
                    <Trash2 size={16} />
                  </button>

                </div>
              )}

              {/* MENU IMAGE - S3 */}

              <div className="menu-image">

                <img
                  src={getImageUrl(item.image)}
                  alt={item.name}
                  onError={(e) => {
                    e.currentTarget.src = "/placeholder.png";
                  }}
                />

              </div>

              {/* MENU DETAILS */}

              <div className="menu-details">

                <h3>{item.name}</h3>

                <p>{item.description}</p>

                <div className="menu-price">
                  ₹{item.price.toFixed(2)}
                </div>

              </div>

            </div>
          ))}

      </div>

      {/* ADD / EDIT POPUP - ADMIN ONLY */}

      {isAdmin && isModalOpen && (
        <div
          className="menu-modal-overlay"
          onClick={closeModal}
        >
          <div
            className="menu-modal"
            onClick={(e) => e.stopPropagation()}
          >

            <div className="menu-modal-header">

              <h2>
                {editingId !== null
                  ? "Edit Menu Item"
                  : "Add Menu Item"}
              </h2>

              <button
                type="button"
                className="close-menu-modal"
                onClick={closeModal}
              >
                <X size={20} />
              </button>

            </div>

            <form onSubmit={handleSubmit}>

              {/* MENU TITLE */}

              <div className="menu-form-group">

                <label>Menu Title</label>

                <input
                  type="text"
                  name="MenuTitle"
                  value={formData.MenuTitle}
                  onChange={handleChange}
                  placeholder="Enter menu title"
                  required
                />

              </div>

              {/* DESCRIPTION */}

              <div className="menu-form-group">

                <label>Description</label>

                <textarea
                  name="Description"
                  value={formData.Description}
                  onChange={handleChange}
                  placeholder="Enter description"
                  required
                />

              </div>

              {/* PRICE */}

              <div className="menu-form-group">

                <label>Price</label>

                <input
                  type="number"
                  name="Price"
                  value={formData.Price}
                  onChange={handleChange}
                  placeholder="Enter price"
                  min="0"
                  step="0.01"
                  required
                />

              </div>

              {/* S3 IMAGE UPLOAD */}

              <div className="menu-form-group">

                <label>Select Menu Image</label>

                <input
                  type="file"
                  accept="image/*"
                  onChange={handleImageChange}
                  required={editingId === null}
                />

                {editingId !== null && !imageFile && (
                  <p>
                    Select a new image only if you want to replace
                    the existing S3 image.
                  </p>
                )}

                {imageFile && (
                  <p>
                    Selected image: {imageFile.name}
                  </p>
                )}

              </div>

              {/* IMAGE PREVIEW */}

              {previewImage && (
                <div className="menu-preview">

                  <img
                    src={previewImage}
                    alt="Menu preview"
                    onError={(e) => {
                      e.currentTarget.src = "/placeholder.png";
                    }}
                  />

                </div>
              )}

              {/* ERROR MESSAGE */}

              {error && (
                <p className="menu-status">
                  {error}
                </p>
              )}

              {/* FORM BUTTONS */}

              <div className="menu-form-buttons">

                <button
                  type="button"
                  className="cancel-menu-btn"
                  onClick={closeModal}
                >
                  Cancel
                </button>

                <button
                  type="submit"
                  className="save-menu-btn"
                  disabled={saving}
                >
                  {saving
                    ? "Saving..."
                    : editingId !== null
                      ? "Update Menu"
                      : "Save Menu"}
                </button>

              </div>

            </form>

          </div>
        </div>
      )}

    </section>
  );
};

export default OurMenu;
