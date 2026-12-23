
import { useEffect, useState, type FormEvent } from "react";
import {
  Coffee,
  MapPin,
  Truck,
  Plus,
  Pencil,
  Trash2,
  X,
  Save,
} from "lucide-react";

import "./AboutUs.css";

interface About {
  id: number;
  imagePath: string;
  title: string;
  description: string;
}

interface AboutFeature {
  id: number;
  aboutId: number;
  imagePath: string;
  title: string;
  description: string;
}

type FormType = "about" | "feature" | null;

const API_BASE_URL =
  import.meta.env.VITE_API_BASE_URL ||
  "https://sscafe-api-gateway.onrender.com";

const ABOUT_API = `${API_BASE_URL}/gatewaymenu/About`;
const ABOUT_FEATURE_API = `${API_BASE_URL}/gatewaymenu/AboutFeature`;

const defaultAboutForm = {
  title: "",
  description: "",
};

const defaultFeatureForm = {
  aboutId: 0,
  title: "",
  description: "",
};

async function readResponse(response: Response) {
  const text = await response.text();

  if (!text) return null;

  try {
    return JSON.parse(text);
  } catch {
    return text;
  }
}

function getArray(data: unknown): any[] {
  if (Array.isArray(data)) return data;

  if (data && typeof data === "object") {
    const result = data as Record<string, unknown>;

    if (Array.isArray(result.data)) return result.data;
    if (Array.isArray(result.items)) return result.items;
    if (Array.isArray(result.result)) return result.result;
  }

  return [];
}

function AboutUs() {
  const [about, setAbout] = useState<About | null>(null);
  const [features, setFeatures] = useState<AboutFeature[]>([]);

  const [isAdmin, setIsAdmin] = useState(false);
  const [loading, setLoading] = useState(true);
  const [saving, setSaving] = useState(false);

  const [formType, setFormType] = useState<FormType>(null);
  const [editingId, setEditingId] = useState<number | null>(null);

  const [aboutForm, setAboutForm] = useState(defaultAboutForm);
  const [featureForm, setFeatureForm] = useState(defaultFeatureForm);

  const [aboutImageFile, setAboutImageFile] = useState<File | null>(null);
  const [featureImageFile, setFeatureImageFile] = useState<File | null>(null);

  const [error, setError] = useState("");

  const getHeaders = (isJson = true) => {
    const token = localStorage.getItem("token");

    return {
      ...(isJson ? { "Content-Type": "application/json" } : {}),
      ...(token ? { Authorization: `Bearer ${token}` } : {}),
    };
  };

  useEffect(() => {
    const checkAdmin = () => {
      const role = localStorage.getItem("role")?.toLowerCase();
      setIsAdmin(role === "admin" || role === "super_admin");
    };

    checkAdmin();

    window.addEventListener("storage", checkAdmin);
    window.addEventListener("authChanged", checkAdmin);

    return () => {
      window.removeEventListener("storage", checkAdmin);
      window.removeEventListener("authChanged", checkAdmin);
    };
  }, []);

  const fetchAbout = async (): Promise<About | null> => {
    const response = await fetch(ABOUT_API, {
      method: "GET",
      headers: getHeaders(),
    });

    if (!response.ok) {
      throw new Error("Unable to load About information.");
    }

    const data = await readResponse(response);
    const aboutList = getArray(data);

    const currentAbout = aboutList.length > 0 ? aboutList[0] : null;

    setAbout(currentAbout);

    return currentAbout as About | null;
  };

  const fetchFeatures = async (aboutId?: number) => {
    const response = await fetch(ABOUT_FEATURE_API, {
      method: "GET",
      headers: getHeaders(),
    });

    if (!response.ok) {
      throw new Error("Unable to load About features.");
    }

    const data = await readResponse(response);
    const featureList = getArray(data);

    const filteredFeatures =
      aboutId !== undefined
        ? featureList.filter(
            (feature: AboutFeature) =>
              Number(feature.aboutId) === aboutId
          )
        : featureList;

    setFeatures(filteredFeatures);
  };

  const loadData = async () => {
    setLoading(true);
    setError("");

    try {
      const currentAbout = await fetchAbout();

      if (currentAbout) {
        await fetchFeatures(currentAbout.id);
      } else {
        setFeatures([]);
      }
    } catch (err) {
      console.error("About section error:", err);

      setError(
        err instanceof Error
          ? err.message
          : "Something went wrong while loading About information."
      );
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    void loadData();
  }, []);

  const openAboutForm = (item?: About) => {
    setError("");
    setFormType("about");
    setEditingId(item?.id ?? null);
    setAboutImageFile(null);

    setAboutForm(
      item
        ? {
            title: item.title ?? "",
            description: item.description ?? "",
          }
        : defaultAboutForm
    );
  };

  const openFeatureForm = (item?: AboutFeature) => {
    if (!about?.id) {
      setError("Please add the main About information first.");
      return;
    }

    setError("");
    setFormType("feature");
    setEditingId(item?.id ?? null);
    setFeatureImageFile(null);

    setFeatureForm(
      item
        ? {
            aboutId: item.aboutId,
            title: item.title ?? "",
            description: item.description ?? "",
          }
        : {
            ...defaultFeatureForm,
            aboutId: about.id,
          }
    );
  };

  const closeForm = () => {
    setFormType(null);
    setEditingId(null);
    setAboutForm(defaultAboutForm);
    setFeatureForm(defaultFeatureForm);
    setAboutImageFile(null);
    setFeatureImageFile(null);
    setError("");
  };

  const handleSubmit = async (event: FormEvent<HTMLFormElement>) => {
    event.preventDefault();

    if (!formType) return;

    setSaving(true);
    setError("");

    try {
      const isAbout = formType === "about";
      const apiUrl = isAbout ? ABOUT_API : ABOUT_FEATURE_API;

      const url = editingId
        ? `${apiUrl}/${editingId}`
        : apiUrl;

      const formData = new FormData();

      if (isAbout) {
        // About ID is included for update requests.
        formData.append("Id", String(editingId ?? 0));
        formData.append("Title", aboutForm.title);
        formData.append("Description", aboutForm.description);

        if (aboutImageFile) {
          formData.append("Image", aboutImageFile);
        }
      } else {
        // FIX: Include the feature ID for both add and update.
        formData.append("Id", String(editingId ?? 0));
        formData.append("AboutId", String(featureForm.aboutId));
        formData.append("Title", featureForm.title);
        formData.append("Description", featureForm.description);

        if (featureImageFile) {
          formData.append("Image", featureImageFile);
        }
      }

      const response = await fetch(url, {
        method: editingId ? "PUT" : "POST",
        headers: getHeaders(false),
        body: formData,
      });

      if (!response.ok) {
        const responseData = await readResponse(response);

        throw new Error(
          typeof responseData === "string"
            ? responseData
            : responseData?.message ||
                `Unable to ${editingId ? "update" : "add"} information.`
        );
      }

      closeForm();
      await loadData();
    } catch (err) {
      console.error("Save error:", err);

      setError(
        err instanceof Error
          ? err.message
          : "Unable to save information."
      );
    } finally {
      setSaving(false);
    }
  };

  const deleteAbout = async () => {
    if (!about) return;

    const confirmed = window.confirm(
      "Are you sure you want to delete this About information?"
    );

    if (!confirmed) return;

    try {
      const response = await fetch(`${ABOUT_API}/${about.id}`, {
        method: "DELETE",
        headers: getHeaders(),
      });

      if (!response.ok) {
        throw new Error("Unable to delete About information.");
      }

      await loadData();
    } catch (err) {
      console.error("Delete About error:", err);

      setError(
        err instanceof Error
          ? err.message
          : "Unable to delete About information."
      );
    }
  };

  const deleteFeature = async (id: number) => {
    const confirmed = window.confirm(
      "Are you sure you want to delete this feature?"
    );

    if (!confirmed) return;

    try {
      const response = await fetch(`${ABOUT_FEATURE_API}/${id}`, {
        method: "DELETE",
        headers: getHeaders(),
      });

      if (!response.ok) {
        throw new Error("Unable to delete feature.");
      }

      await fetchFeatures(about?.id);
    } catch (err) {
      console.error("Delete feature error:", err);

      setError(
        err instanceof Error
          ? err.message
          : "Unable to delete feature."
      );
    }
  };

  const getFeatureIcon = (title: string) => {
    const value = title.toLowerCase();

    if (value.includes("branch") || value.includes("location")) {
      return <MapPin size={32} />;
    }

    if (value.includes("deliver") || value.includes("truck")) {
      return <Truck size={32} />;
    }

    return <Coffee size={32} />;
  };

  if (loading) {
    return (
      <section className="about-section" id="about">
        <p className="about-loading">Loading About Us...</p>
      </section>
    );
  }

  return (
    <section className="about-section" id="about">
      <div className="about-heading">
        <span>ABOUT US</span>
        <h2>WHY CHOOSE US</h2>
      </div>

      {error && <p className="about-error">{error}</p>}

      {isAdmin && (
        <div className="about-admin-actions">
          {about ? (
            <>
              <button
                type="button"
                className="about-admin-icon edit"
                title="Edit About"
                onClick={() => openAboutForm(about)}
              >
                <Pencil size={17} />
              </button>

              <button
                type="button"
                className="about-admin-icon delete"
                title="Delete About"
                onClick={deleteAbout}
              >
                <Trash2 size={17} />
              </button>
            </>
          ) : (
            <button
              type="button"
              className="about-admin-icon add"
              title="Add About"
              onClick={() => openAboutForm()}
            >
              <Plus size={17} />
            </button>
          )}
        </div>
      )}

      {about ? (
        <div className="about-container">
          <div className="about-image">
            <img
              src={about.imagePath}
              alt={about.title || "Freshly prepared coffee"}
            />
          </div>

          <div className="about-content">
            <h3>{about.title}</h3>
            <p>{about.description}</p>

            <a href="#menu" className="about-btn">
              Read More
            </a>

            <div className="about-features">
              {features.map((feature) => (
                <div
                  className="about-feature-card"
                  key={feature.id}
                >
                  {isAdmin && (
                    <div className="about-feature-actions">
                      <button
                        type="button"
                        className="about-admin-icon edit"
                        title="Edit Feature"
                        onClick={() => openFeatureForm(feature)}
                      >
                        <Pencil size={14} />
                      </button>

                      <button
                        type="button"
                        className="about-admin-icon delete"
                        title="Delete Feature"
                        onClick={() => deleteFeature(feature.id)}
                      >
                        <Trash2 size={14} />
                      </button>
                    </div>
                  )}

                  <div className="about-feature-icon">
                    {getFeatureIcon(feature.title)}
                  </div>

                  <h4>{feature.title}</h4>
                  <p>{feature.description}</p>
                </div>
              ))}

              {isAdmin && (
                <button
                  type="button"
                  className="about-add-feature-btn"
                  onClick={() => openFeatureForm()}
                >
                  <Plus size={18} />
                  Add Feature
                </button>
              )}
            </div>
          </div>
        </div>
      ) : (
        isAdmin && (
          <div className="about-empty">
            <p>About information has not been added yet.</p>

            <button
              type="button"
              className="about-add-feature-btn"
              onClick={() => openAboutForm()}
            >
              <Plus size={18} />
              Add About Information
            </button>
          </div>
        )
      )}

      {formType && (
        <div
          className="about-admin-overlay"
          onClick={closeForm}
        >
          <div
            className="about-admin-modal"
            onClick={(event) => event.stopPropagation()}
          >
            <div className="about-admin-modal-header">
              <h3>
                {editingId ? "Edit" : "Add"}{" "}
                {formType === "about" ? "About" : "Feature"}
              </h3>

              <button
                type="button"
                className="about-admin-close"
                onClick={closeForm}
                aria-label="Close"
              >
                <X size={21} />
              </button>
            </div>

            <form onSubmit={handleSubmit}>
              <label className="about-admin-label">
                Select {formType === "about" ? "About" : "Feature"} Image
              </label>

              <input
                className="about-admin-input"
                type="file"
                accept="image/*"
                onChange={(event) => {
                  const file = event.target.files?.[0] ?? null;

                  if (formType === "about") {
                    setAboutImageFile(file);
                  } else {
                    setFeatureImageFile(file);
                  }
                }}
                required={
                  !editingId ||
                  (formType === "about"
                    ? !about?.imagePath
                    : !features.find((item) => item.id === editingId)?.imagePath)
                }
              />

              {(formType === "about"
                ? aboutImageFile
                : featureImageFile) && (
                <p className="about-selected-file">
                  Selected image:{" "}
                  {formType === "about"
                    ? aboutImageFile?.name
                    : featureImageFile?.name}
                </p>
              )}

              {editingId && (
                <p className="about-current-image">
                  Leave the image field empty to keep the existing image.
                </p>
              )}

              <label className="about-admin-label">
                Title
              </label>

              <input
                className="about-admin-input"
                type="text"
                placeholder="Enter title"
                value={
                  formType === "about"
                    ? aboutForm.title
                    : featureForm.title
                }
                onChange={(event) => {
                  const value = event.target.value;

                  if (formType === "about") {
                    setAboutForm((previous) => ({
                      ...previous,
                      title: value,
                    }));
                  } else {
                    setFeatureForm((previous) => ({
                      ...previous,
                      title: value,
                    }));
                  }
                }}
                required
              />

              <label className="about-admin-label">
                Description
              </label>

              <textarea
                className="about-admin-input about-admin-textarea"
                placeholder="Enter description"
                value={
                  formType === "about"
                    ? aboutForm.description
                    : featureForm.description
                }
                onChange={(event) => {
                  const value = event.target.value;

                  if (formType === "about") {
                    setAboutForm((previous) => ({
                      ...previous,
                      description: value,
                    }));
                  } else {
                    setFeatureForm((previous) => ({
                      ...previous,
                      description: value,
                    }));
                  }
                }}
                required
              />

              <button
                type="submit"
                className="about-admin-save"
                disabled={saving}
              >
                <Save size={17} />
                {saving
                  ? "Saving..."
                  : editingId
                    ? "Update"
                    : "Save"}
              </button>
            </form>
          </div>
        </div>
      )}
    </section>
  );
}

export default AboutUs;
