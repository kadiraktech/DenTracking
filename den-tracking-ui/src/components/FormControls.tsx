export const TextInput = ({
  label,
  type = "text",
  value,
  onChange,
  required = false
}: {
  label: string;
  type?: string;
  value: string;
  onChange: (value: string) => void;
  required?: boolean;
}) => (
  <label className="field">
    <span>{label}</span>
    <input type={type} value={value} onChange={(e) => onChange(e.target.value)} required={required} />
  </label>
);

export const TextAreaInput = ({
  label,
  value,
  onChange,
  required = false
}: {
  label: string;
  value: string;
  onChange: (value: string) => void;
  required?: boolean;
}) => (
  <label className="field">
    <span>{label}</span>
    <textarea value={value} onChange={(e) => onChange(e.target.value)} required={required} />
  </label>
);

export const SelectInput = ({
  label,
  value,
  options,
  onChange
}: {
  label: string;
  value: string;
  options: { label: string; value: string }[];
  onChange: (value: string) => void;
}) => (
  <label className="field">
    <span>{label}</span>
    <select value={value} onChange={(e) => onChange(e.target.value)}>
      {options.map((option) => (
        <option value={option.value} key={option.value}>
          {option.label}
        </option>
      ))}
    </select>
  </label>
);
