/** @type {import('tailwindcss').Config} */
export default {
  content: [
    "./index.html",
    "./src/**/*.{js,ts,jsx,tsx}",
  ],
  theme: {
    extend: {
      colors: {
        'bg-primary': "#0a0a0c",
        'bg-secondary': "#141417",
        'bg-tertiary': "#1c1c21",
        'text-primary': "#ffffff",
        'text-secondary': "#94a3b8",
        'text-muted': "#64748b",
        'accent-primary': "#6366f1",
        'accent-secondary': "#a855f7"
      },
      fontFamily: {
        main: ['Outfit', 'sans-serif'],
        body: ['Inter', 'sans-serif'],
      },
      backgroundImage: {
        'accent-gradient': 'linear-gradient(135deg, #6366f1 0%, #a855f7 100%)',
      }
    },
  },
  plugins: [],
}

