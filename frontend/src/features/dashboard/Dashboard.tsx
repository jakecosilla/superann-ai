import { 
  Users, 
  DollarSign, 
  ShieldCheck, 
  TrendingUp, 
  Bell,
  AlertTriangle,
  FileWarning,
  type LucideIcon
} from 'lucide-react';
import { 
  AreaChart, 
  Area, 
  XAxis, 
  YAxis, 
  CartesianGrid, 
  Tooltip, 
  ResponsiveContainer 
} from 'recharts';

const data = [
  { name: 'Jan', contributions: 45000 },
  { name: 'Feb', contributions: 52000 },
  { name: 'Mar', contributions: 48000 },
  { name: 'Apr', contributions: 61000 },
  { name: 'May', contributions: 55000 },
  { name: 'Jun', contributions: 67000 },
];

const mockAlerts = [
  { id: 1, title: 'Missing Fund Details', desc: '3 employees in Perth office are missing SuperFund IDs.', icon: ShieldCheck, color: 'text-amber-500', bg: 'bg-amber-500/10' },
  { id: 2, title: 'Late SG Payment', desc: 'Q1 contributions for 15 employees are approaching deadline.', icon: AlertTriangle, color: 'text-red-400', bg: 'bg-red-400/10' },
  { id: 3, title: 'Incorrect TFN', desc: 'Mismatch detected for John Doe. Resolution required.', icon: FileWarning, color: 'text-amber-500', bg: 'bg-amber-500/10' }
];

interface StatCardProps {
  title: string;
  value: string;
  icon: LucideIcon;
  trend?: number;
}

const StatCard = ({ title, value, icon: Icon, trend }: StatCardProps) => (
  <div className="glass p-6 flex flex-col gap-2 bg-bg-secondary/30 border-white/5">
    <div className="flex justify-between items-center text-text-secondary">
      <span className="text-sm font-medium">{title}</span>
      <Icon size={20} />
    </div>
    <div className="flex items-center gap-4">
      <span className="text-2xl font-bold text-text-primary">{value}</span>
      {trend && (
        <span className={`text-xs px-2 py-0.5 rounded-full ${trend > 0 ? 'bg-green-500/10 text-green-400' : 'bg-red-500/10 text-red-400'}`}>
          {trend > 0 ? '+' : ''}{trend}%
        </span>
      )}
    </div>
  </div>
);

const Dashboard = () => {
  return (
    <div className="flex flex-col gap-8 p-8 max-w-7xl mx-auto w-full">
      <div className="flex justify-between items-center">
        <div>
          <h1 className="text-3xl font-bold text-text-primary">Employer Overview</h1>
          <p className="text-text-secondary mt-1">Real-time superannuation insights & compliance</p>
        </div>
        <div className="flex gap-4">
          <button className="btn glass relative border-0 bg-white/5 hover:bg-white/10 text-text-primary">
            <Bell size={18} />
            <span className="absolute top-1 right-2 w-2 h-2 rounded-full bg-red-500"></span>
          </button>
          <button className="btn btn-primary border-0 bg-accent-gradient hover:opacity-90 shadow-lg shadow-accent-primary/20 text-white font-medium px-6 py-2.5 rounded-xl transition-all">
            Bulk Upload Payroll
          </button>
        </div>
      </div>

      <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-4 gap-6">
        <StatCard title="Total Super Owed" value="$128,450" icon={DollarSign} trend={8.2} />
        <StatCard title="Active Employees" value="1,248" icon={Users} trend={12.5} />
        <StatCard title="Compliance Score" value="98.4%" icon={ShieldCheck} trend={0.5} />
        <StatCard title="Estimated Savings" value="$4,200" icon={TrendingUp} trend={3.1} />
      </div>

      <div className="grid grid-cols-1 lg:grid-cols-3 gap-6">
        <div className="lg:col-span-2 glass p-6 h-[400px] bg-bg-secondary/30 border-white/5">
          <h3 className="text-lg font-semibold mb-6 text-text-primary">Contribution Trends</h3>
          <div className="h-full pb-8">
            <ResponsiveContainer width="100%" height="100%">
              <AreaChart data={data}>
                <defs>
                  <linearGradient id="colorValue" x1="0" y1="0" x2="0" y2="1">
                    <stop offset="5%" stopColor="#6366f1" stopOpacity={0.3}/>
                    <stop offset="95%" stopColor="#6366f1" stopOpacity={0}/>
                  </linearGradient>
                </defs>
                <CartesianGrid strokeDasharray="3 3" vertical={false} stroke="rgba(255,255,255,0.05)" />
                <XAxis dataKey="name" axisLine={false} tickLine={false} tick={{fill: '#94a3b8', fontSize: 12}} />
                <YAxis axisLine={false} tickLine={false} tick={{fill: '#94a3b8', fontSize: 12}} />
                <Tooltip 
                  contentStyle={{ backgroundColor: '#1c1c21', border: '1px solid rgba(255,255,255,0.1)', borderRadius: '8px' }}
                  itemStyle={{ color: '#ffffff' }}
                />
                <Area type="monotone" dataKey="contributions" stroke="#6366f1" strokeWidth={2} fillOpacity={1} fill="url(#colorValue)" />
              </AreaChart>
            </ResponsiveContainer>
          </div>
        </div>

        <div className="glass p-6 flex flex-col items-start justify-start w-full gap-2 bg-bg-secondary/30 border-white/5">
          <h3 className="text-lg font-semibold mb-4 w-full text-text-primary">Compliance Alerts</h3>
          <div className="flex flex-col gap-4 w-full">
            {mockAlerts.map((alert) => {
              const Icon = alert.icon;
              return (
                <div key={alert.id} className="flex gap-4 p-4 rounded-xl bg-white/5 border border-white/5 hover:border-white/10 transition-colors w-full group cursor-pointer">
                  <div className={`shrink-0 w-10 h-10 rounded-full flex items-center justify-center ${alert.bg} ${alert.color}`}>
                    <Icon size={20} />
                  </div>
                  <div className="flex flex-col gap-1 w-full flex-wrap">
                    <span className="text-sm font-medium text-text-primary group-hover:text-accent-primary transition-colors">{alert.title}</span>
                    <span className="text-xs text-text-secondary leading-tight">{alert.desc}</span>
                  </div>
                </div>
              );
            })}
          </div>
          <button className="w-full mt-auto block p-3 text-sm text-center text-text-primary bg-white/5 hover:bg-white/10 rounded-lg transition-all border border-white/5 cursor-pointer mt-6">
            View All Alerts
          </button>
        </div>
      </div>
    </div>
  );
};

export default Dashboard;
