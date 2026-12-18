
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
  ImagePath: string;
}

const API_BASE_URL =
  import.meta.env.VITE_API_BASE_URL ||
  "https://sscafe-api-gateway.onrender.com";

const API_URL = `${API_BASE_URL}/gatewaymenu/Menu`;

// Automatically load images from src/assets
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

const emptyForm: MenuForm = {
  MenuTitle: "",
  Description: "",
  Price: "",
  ImagePath: "",
};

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
  const [saving, setSaving] = useState(false);

  // Only admin can add, edit or delete menu items
  const isAdmin = userRole.trim().toLowerCase() === "admin";

  // Update role immediately after login or logout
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

  // Fetch menu items from backend
  const fetchMenuItems = async () => {
    try {
      setLoading(true);
      setError("");

      const token = localStorage.getItem("token");

      const response = await fetch(API_URL, {
        method: "GET",
        headers: {
          "Content-Type": "application/json",
          ...(token ? { Authorization: `Bearer ${token}` } : {}),
        },
      });

      if (!response.ok) {
        throw new Error("Failed to fetch menu items.");
      }

      const result = await response.json();

      // Supports API responses such as:
      // [ ... ]
      // { data: [ ... ] }
      // { Data: [ ... ] }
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
        err instanceof Error ? err.message : "Something went wrong."
      );
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    fetchMenuItems();
  }, []);

  // Open Add popup
  const handleAdd = () => {
    setEditingId(null);
    setFormData(emptyForm);
    setIsModalOpen(true);
  };

  // Open Edit popup
  const handleEdit = (item: MenuItem) => {
    setEditingId(item.id);

    setFormData({
      MenuTitle: item.name,
      Description: item.description,
      Price: String(item.price),
      ImagePath: item.image.split(/[\\/]/).pop() || "",
    });

    setIsModalOpen(true);
  };

  // Handle form input changes
  const handleChange = (
    e: ChangeEvent<HTMLInputElement | HTMLTextAreaElement | HTMLSelectElement>
  ) => {
    const { name, value } = e.target;

    setFormData((previous) => ({
      ...previous,
      [name]: value,
    }));
  };

  // Add or Update menu item
  const handleSubmit = async (e: FormEvent<HTMLFormElement>) => {
    e.preventDefault();

    if (!isAdmin) return;

    try {
      setSaving(true);

      const token = localStorage.getItem("token");

      const payload = {
        MenuTitle: formData.MenuTitle,
        Description: formData.Description,
        Price: Number(formData.Price),
        ImagePath: formData.ImagePath,
      };

      const isEditing = editingId !== null;

      const response = await fetch(
        isEditing ? `${API_URL}/${editingId}` : API_URL,
        {
          method: isEditing ? "PUT" : "POST",
          headers: {
            "Content-Type": "application/json",
            ...(token ? { Authorization: `Bearer ${token}` } : {}),
          },
          body: JSON.stringify(payload),
        }
      );

      if (!response.ok) {
        const message = await response.text();
        throw new Error(message || "Unable to save menu item.");
      }

      setIsModalOpen(false);
      setEditingId(null);
      setFormData(emptyForm);

      await fetchMenuItems();
    } catch (err) {
      console.error("Menu save error:", err);
      alert(
        err instanceof Error ? err.message : "Unable to save menu item."
      );
    } finally {
      setSaving(false);
    }
  };

  // Delete menu item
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
        err instanceof Error ? err.message : "Unable to delete menu item."
      );
    }
  };

  // Close popup
  const closeModal = () => {
    setIsModalOpen(false);
    setEditingId(null);
    setFormData(emptyForm);
  };

  return (
    <section className="menu-section" id="menu">

      {/* Section Heading */}
      <div className="menu-heading">
        <span>OUR MENU</span>
        <h2>Popular Menu</h2>

        {/* Add icon - Admin only */}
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

      {/* Dynamic Menu Items */}
      <div className="menu-container">

        {loading && (
          <p className="menu-status">Loading menu items...</p>
        )}

        {!loading && error && (
          <p className="menu-status">{error}</p>
        )}

        {!loading && !error && menuItems.length === 0 && (
          <p className="menu-status">No menu items available.</p>
        )}

        {!loading &&
          menuItems.map((item) => (
            <div className="menu-card" key={item.id}>

              {/* Existing Animated Border Corners */}
              <span className="menu-corner top-left"></span>
              <span className="menu-corner top-right"></span>
              <span className="menu-corner bottom-left"></span>
              <span className="menu-corner bottom-right"></span>

              {/* Edit and Delete - Admin only */}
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

              {/* Existing Coffee Image */}
              <div className="menu-image">
                <img
                  src={getImageUrl(item.image)}
                  alt={item.name}
                  onError={(e) => {
                    e.currentTarget.src = "/placeholder.png";
                  }}
                />
              </div>

              {/* Existing Menu Details */}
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

      {/* Add / Edit Popup - Admin only */}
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
                {editingId !== null ? "Edit Menu Item" : "Add Menu Item"}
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

              <div className="menu-form-group">
                <label>Select Menu Image</label>

                <select
                  name="ImagePath"
                  value={formData.ImagePath}
                  onChange={handleChange}
                  required
                >
                  <option value="">Select image</option>

                  {Object.keys(imageFiles).map((path) => {
                    const fileName = path.split("/").pop() || path;

                    return (
                      <option key={path} value={fileName}>
                        {fileName}
                      </option>
                    );
                  })}
                </select>
              </div>

              {/* Image Preview */}
              {formData.ImagePath && (
                <div className="menu-preview">
                  <img
                    src={getImageUrl(formData.ImagePath)}
                    alt="Menu preview"
                  />
                </div>
              )}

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
