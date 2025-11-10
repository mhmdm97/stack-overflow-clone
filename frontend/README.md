# Stack Overflow Clone - Frontend

A modern, responsive Stack Overflow clone frontend built with React 18, TypeScript, Vite, Tailwind CSS, and MSAL for authentication.

## Features

- **Modern Stack**: React 18, TypeScript, Vite
- **Styling**: Tailwind CSS with dark/light mode
- **Authentication**: MSAL (@azure/msal-react) with mock mode for development
- **Routing**: React Router v6
- **API Client**: Axios with interceptors
- **Markdown Support**: react-markdown with syntax highlighting
- **Accessibility**: WCAG AA compliant, ARIA labels, keyboard navigation
- **Responsive**: Mobile-first design

## Prerequisites

- [Node.js](https://nodejs.org/) (v18 or higher)
- npm or yarn

## Getting Started

### 1. Install Dependencies

```bash
cd frontend
npm install
```

### 2. Configure Environment Variables

The `.env` file is already configured for development mode:

```env
VITE_API_URL=https://localhost:5001/api
VITE_USE_MOCK_AUTH=true
```

**For Azure AD Authentication (Production):**

Update `.env`:
```env
VITE_USE_MOCK_AUTH=false
VITE_AZURE_CLIENT_ID=your-client-id
VITE_AZURE_TENANT_ID=your-tenant-id
```

### 3. Start Development Server

```bash
npm run dev
```

The application will be available at `http://localhost:5173`

## Development Mode - Mock Authentication

When `VITE_USE_MOCK_AUTH=true`, log in with any email without Azure AD.

## Project Structure

```
frontend/src/
├── components/        # Reusable components
├── pages/            # Page components
├── context/          # React contexts (Auth, Theme)
├── services/         # API service layer
├── types/            # TypeScript interfaces
├── config/           # Configuration files
└── utils/            # Utility functions
```

## Theme Support

- Light and dark modes with system preference detection
- Persisted in localStorage

## Building for Production

```bash
npm run build
```

Output in `dist/` directory.

## License

MIT
