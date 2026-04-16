import { useState, useEffect } from "react";
import HabitCard from "./components/HabitCard";
import HabitForm from "./components/HabitForm";
import { obtenerHabits, crearHabit, eliminarHabit, registrarLog } from "./services/habitService";
import { CheckSquare } from "lucide-react";

export default function App() {
  const [habits, setHabits] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState(null);
  const [mostrarForm, setMostrarForm] = useState(false);

  useEffect(() => {
    cargarHabits();
  }, []);

  async function cargarHabits() {
    try {
      setLoading(true);
      const data = await obtenerHabits();
      setHabits(data);
      setError(null);
    } catch (e) {
      setError("No se pudo conectar con el servidor.");
    } finally {
      setLoading(false);
    }
  }

  async function handleCrear(dto) {
    const nuevo = await crearHabit(dto);
    setHabits((prev) => [...prev, nuevo]);
    setMostrarForm(false);
  }

  async function handleCompletar(id, completado) {
    await registrarLog({ habitId: id, fecha: new Date().toISOString(), completado });
    await cargarHabits();
  }

  async function handleEliminar(id) {
    if (!confirm("¿Eliminar este hábito?")) return;
    await eliminarHabit(id);
    setHabits((prev) => prev.filter((h) => h.id !== id));
  }

  const completadosHoy = habits.filter((h) => h.completadoHoy).length;

  return (
    <div className="app">
      {/* Header */}
      <header className="header">
        <div className="header-content">
          <div className="header-titulo">
            <CheckSquare size={28} />
            <h1>HabitTracker</h1>
          </div>
          <div className="header-stats">
            <span>{completadosHoy}/{habits.length} hoy</span>
            <button className="btn-nuevo" onClick={() => setMostrarForm(!mostrarForm)}>
              {mostrarForm ? "Cancelar" : "+ Nuevo"}
            </button>
          </div>
        </div>
      </header>

      <main className="main">
        {/* Formulario */}
        {mostrarForm && (
          <div className="form-container">
            <HabitForm onCrear={handleCrear} />
          </div>
        )}

        {/* Resumen del día */}
        {habits.length > 0 && (
          <div className="resumen">
            <div className="resumen-barra-container">
              <div
                className="resumen-barra"
                style={{ width: `${habits.length > 0 ? (completadosHoy / habits.length) * 100 : 0}%` }}
              />
            </div>
            <p className="resumen-texto">
              {completadosHoy === habits.length && habits.length > 0
                ? "🎉 ¡Completaste todos tus hábitos hoy!"
                : `Te faltan ${habits.length - completadosHoy} hábito(s) por completar`}
            </p>
          </div>
        )}

        {/* Estados */}
        {loading && <p className="estado-texto">Cargando hábitos...</p>}
        {error && <p className="estado-texto error">{error}</p>}

        {/* Lista de hábitos */}
        {!loading && !error && habits.length === 0 && (
          <div className="empty-state">
            <p>😴 No tienes hábitos aún.</p>
            <p>¡Crea tu primero con el botón "+ Nuevo"!</p>
          </div>
        )}

        <div className="habits-grid">
          {habits.map((habit) => (
            <HabitCard
              key={habit.id}
              habit={habit}
              onCompletar={handleCompletar}
              onEliminar={handleEliminar}
            />
          ))}
        </div>
      </main>
    </div>
  );
}