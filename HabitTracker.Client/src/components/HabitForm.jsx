import { useState } from "react";
import { PlusCircle } from "lucide-react";

const ICONOS = ["⭐", "💪", "📚", "🏃", "💧", "🧘", "🎯", "🍎", "😴", "✍️"];

export default function HabitForm({ onCrear }) {
  const [nombre, setNombre] = useState("");
  const [descripcion, setDescripcion] = useState("");
  const [icono, setIcono] = useState("⭐");
  const [loading, setLoading] = useState(false);

  async function handleSubmit(e) {
    e.preventDefault();
    if (!nombre.trim()) return;

    setLoading(true);
    try {
      await onCrear({ nombre, descripcion, icono });
      setNombre("");
      setDescripcion("");
      setIcono("⭐");
    } finally {
      setLoading(false);
    }
  }

  return (
    <form className="habit-form" onSubmit={handleSubmit}>
      <h2 className="form-titulo">Nuevo Hábito</h2>

      <div className="form-group">
        <label>Ícono</label>
        <div className="iconos-grid">
          {ICONOS.map((i) => (
            <button
              key={i}
              type="button"
              className={`icono-btn ${icono === i ? "seleccionado" : ""}`}
              onClick={() => setIcono(i)}
            >
              {i}
            </button>
          ))}
        </div>
      </div>

      <div className="form-group">
        <label>Nombre *</label>
        <input
          type="text"
          value={nombre}
          onChange={(e) => setNombre(e.target.value)}
          placeholder="Ej: Tomar agua"
          maxLength={50}
        />
      </div>

      <div className="form-group">
        <label>Descripción</label>
        <input
          type="text"
          value={descripcion}
          onChange={(e) => setDescripcion(e.target.value)}
          placeholder="Ej: 8 vasos al día"
        />
      </div>

      <button type="submit" className="btn-crear" disabled={loading || !nombre.trim()}>
        <PlusCircle size={18} />
        {loading ? "Creando..." : "Crear Hábito"}
      </button>
    </form>
  );
}