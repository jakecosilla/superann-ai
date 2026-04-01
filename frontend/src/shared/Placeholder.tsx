
interface PlaceholderProps {
  title: string;
}

const Placeholder = ({ title }: PlaceholderProps) => (
  <div className="flex items-center justify-center p-8 h-full bg-bg-primary">
    <div className="glass p-12 text-center rounded-2xl w-full max-w-lg border border-white/5 bg-bg-secondary/30 backdrop-blur-xl">
      <h2 className="text-2xl font-main font-bold mb-2 text-text-primary">{title} Page</h2>
      <p className="text-text-secondary">This section is currently under development.</p>
    </div>
  </div>
);

export default Placeholder;
