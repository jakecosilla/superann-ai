import { Outlet, NavLink } from 'react-router-dom';
import { LayoutDashboard, Users, CreditCard, PieChart, ShieldCheck, Settings, LogOut, type LucideIcon } from 'lucide-react';

interface NavItemProps {
  to: string;
  icon: LucideIcon;
  label: string;
}

const NavItem = ({ icon: Icon, label, to }: NavItemProps) => (
  <NavLink
    to={to}
    className={({ isActive }) => 
      `flex items-center gap-3 px-4 py-3 rounded-xl transition-all cursor-pointer group ${
        isActive 
          ? 'bg-bg-primary border border-white/10 text-text-primary' 
          : 'text-text-secondary hover:text-text-primary hover:bg-white/5'
      }`
    }
  >
    {({ isActive }) => (
      <>
        <Icon size={20} className={isActive ? 'text-accent-primary' : 'group-hover:text-accent-primary'} />
        <span className="text-sm font-medium">{label}</span>
      </>
    )}
  </NavLink>
);

function App() {
  return (
    <div className="flex min-h-screen bg-bg-primary text-text-primary font-body">
      {/* Sidebar */}
      <aside className="w-64 border-r border-white/5 p-6 flex flex-col gap-8 bg-bg-secondary/30 backdrop-blur-xl">
        <div className="flex items-center gap-3 px-4">
          <div className="w-10 h-10 rounded-xl bg-accent-gradient flex items-center justify-center text-white shadow-lg shadow-accent-primary/20">
            <ShieldCheck size={24} />
          </div>
          <span className="text-xl font-bold font-main tracking-tight">SuperAnn AI</span>
        </div>

        <nav className="flex flex-col gap-1 flex-1">
          <NavItem to="/" icon={LayoutDashboard} label="Dashboard" />
          <NavItem to="/employees" icon={Users} label="Employees" />
          <NavItem to="/contributions" icon={CreditCard} label="Contributions" />
          <NavItem to="/reports" icon={PieChart} label="Reports" />
          <NavItem to="/compliance" icon={ShieldCheck} label="Compliance" />
          <NavItem to="/settings" icon={Settings} label="Settings" />
        </nav>

        <div className="flex flex-col gap-4 mt-auto">
          <div className="glass p-4 rounded-xl flex items-center gap-3 bg-white/5 border border-white/5">
            <div className="w-10 h-10 rounded-full bg-accent-primary/10 flex items-center justify-center">
              <span className="text-xs font-bold text-accent-primary">JR</span>
            </div>
            <div className="flex flex-col">
              <span className="text-sm font-medium">Jake Rayosilla</span>
              <span className="text-[10px] text-text-secondary">Employer Admin</span>
            </div>
          </div>
          <button className="flex items-center gap-3 px-4 py-3 text-text-secondary hover:text-red-400 transition-colors w-full text-left bg-transparent border-0 cursor-pointer group">
            <LogOut size={20} className="group-hover:translate-x-0.5 transition-transform" />
            <span className="text-sm font-medium">Log out</span>
          </button>
        </div>
      </aside>

      {/* Main Content */}
      <main className="flex-1 overflow-y-auto w-full">
        <Outlet />
      </main>
    </div>
  );
}

export default App;
