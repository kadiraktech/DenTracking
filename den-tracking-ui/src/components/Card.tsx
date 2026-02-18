export const Card = ({ title, children }: { title: string; children: React.ReactNode }) => {
  return (
    <section className="card">
      <h3>{title}</h3>
      <div>{children}</div>
    </section>
  );
};
