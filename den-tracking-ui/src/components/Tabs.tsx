export const Tabs = ({
  active,
  tabs,
  onChange
}: {
  active: string;
  tabs: { key: string; label: string }[];
  onChange: (key: string) => void;
}) => (
  <div className="tabs">
    {tabs.map((tab) => (
      <button
        key={tab.key}
        type="button"
        className={tab.key === active ? "active" : ""}
        onClick={() => onChange(tab.key)}
      >
        {tab.label}
      </button>
    ))}
  </div>
);
