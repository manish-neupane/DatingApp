/** @type {import('tailwindcss').Config} */
module.exports = {
  content: [
    "./src/**/*.{html,ts}",
  ],
  theme: {
    extend: {},
  },
  plugins: [require('daisyui')],
  daisyui: {
    themes: [
      {
        mylight: {
          "primary": "#3b82f6",
          "secondary": "#f43f5e",
          "accent": "#8b5cf6",
          "neutral": "#1f2937",
          "base-100": "#ffffff",     // pure white background
          "base-200": "#f3f4f6",     // light gray
          "base-300": "#e5e7eb",     // medium light gray
          "base-content": "#1f2937", // dark text
        },
      },
      // You can add more themes here or just keep this one
    ],
    darkTheme: "dark", // or false to disable dark mode
    base: true,
    styled: true,
    utils: true,
    logs: false,
  },
}