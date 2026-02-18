import { useToast } from "../context/ToastContext";

export const Toasts = () => {
  const { toasts, remove } = useToast();

  return (
    <div className="toast-root">
      {toasts.map((toast) => (
        <button
          key={toast.id}
          className={`toast toast-${toast.type}`}
          onClick={() => remove(toast.id)}
          type="button"
        >
          {toast.message}
        </button>
      ))}
    </div>
  );
};
