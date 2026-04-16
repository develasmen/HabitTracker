import { Trash2, Flame } from "lucide-react";

export default function HabitCard({ habit, onCompletar, onEliminar }) {
  return (
    <div className={`habit-card ${habit.completadoHoy ? "completado" : ""}`}>
      <div className="habit-card-header">
        <span className="habit-icono">{habit.icono}</span>
        <div className="habit-info">
          <h3 className="habit-nombre">{habit.nombre}</h3>
          <p className="habit-descripcion">{habit.descripcion}</p>
        </div>
        <button
          className="btn-eliminar"
          onClick={() => onEliminar(habit.id)}
          title="Eliminar hábito"
        >
          <Trash2 size={18} />
        </button>
      </div>

      <div className="habit-card-footer">
        <div className="racha">
          <Flame size={16} className={habit.rachaActual > 0 ? "racha-activa" : "racha-inactiva"} />
          <span>{habit.rachaActual} día{habit.rachaActual !== 1 ? "s" : ""} de racha</span>
        </div>

        <button
          className={`btn-completar ${habit.completadoHoy ? "completado" : ""}`}
          onClick={() => onCompletar(habit.id, !habit.completadoHoy)}
        >
          {habit.completadoHoy ? "✓ Completado" : "Marcar hoy"}
        </button>
      </div>
    </div>
  );
}