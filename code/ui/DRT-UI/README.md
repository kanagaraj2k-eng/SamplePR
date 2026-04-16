# DRT-UI - Production-Ready Angular Application

A modern, scalable Angular application built with Angular 17+ and Angular Material.

## Features

- ✅ **Standalone Components** - Modern Angular architecture
- ✅ **Angular Material** - Material Design components
- ✅ **Lazy Loading** - Optimized route-based code splitting
- ✅ **Authentication** - JWT-based auth with guards and interceptors
- ✅ **Responsive Design** - Mobile-first approach
- ✅ **TypeScript** - Strong typing and better developer experience
- ✅ **SCSS** - Advanced styling with variables and mixins
- ✅ **Reusable Components** - Shared component library
- ✅ **API Integration** - Structured service layer
- ✅ **Error Handling** - Global error handling

## Project Structure

```
src/
├── app/
│   ├── core/                    # Core functionality
│   │   ├── constants/           # API constants
│   │   ├── guards/              # Route guards
│   │   ├── interceptors/        # HTTP interceptors
│   │   └── services/            # Core services
│   ├── features/                # Feature modules
│   │   ├── auth/                # Authentication
│   │   ├── dashboard/           # Dashboard
│   │   ├── management/          # Management CRUD
│   │   ├── reports/             # Reports
│   │   ├── profile/             # User profile
│   │   ├── settings/            # Settings
│   │   └── error/               # Error pages
│   ├── shared/                  # Shared resources
│   │   ├── components/          # Reusable components
│   │   └── styles/              # Global styles
│   ├── app.component.*          # Root component
│   ├── app.config.ts            # App configuration
│   └── app.routes.ts            # Route definitions
└── main.ts                      # Application entry point
```

## Prerequisites

- Node.js (v18 or higher)
- npm or yarn
- Angular CLI (`npm install -g @angular/cli`)

## Installation

```bash
# Install dependencies
npm install

# or using yarn
yarn install
```

## Development

```bash
# Start development server
npm start

# The application will be available at http://localhost:4200
```

## Build

```bash
# Build for production
npm run build:prod

# Output will be in dist/ folder
```

## Testing

```bash
# Run unit tests
npm test

# Run linting
npm run lint
```

## Key Components

### Core Services

- **StorageService** - Local storage management
- **HttpErrorHandlerService** - Centralized error handling

### Shared Components

- **AppHeaderComponent** - Application header with navigation
- **StatusChipComponent** - Status badge component
- **AppPaginationComponent** - Pagination component
- **SearchFilterBarComponent** - Search and filter bar

### Features

- **Dashboard** - Main dashboard with statistics and recent activity
- **Management** - CRUD operations with table, search, and pagination
- **Authentication** - Login page with form validation
- **Reports** - Reports and analytics
- **Profile** - User profile management
- **Settings** - Application settings

## API Integration

The application is designed to integrate with a RESTful API. Update the base URL in:

```typescript
// src/app/core/constants/api.constants.ts
export const API_CONFIG = {
  BASE_URL: 'https://your-api-url.com/api/v1',
  TIMEOUT: 30000,
  RETRY_ATTEMPTS: 3
};
```

## Authentication

The application includes:

- JWT token-based authentication
- Auth guard for protected routes
- Auth interceptor for automatic token injection
- Secure storage service

## Styling

The application uses SCSS with:

- Global variables for colors, spacing, typography
- Reusable mixins for common patterns
- Material Design theme customization
- Responsive breakpoints

## Environment Configuration

Update API endpoints and other environment-specific settings in:

- `src/app/core/constants/api.constants.ts`

## Browser Support

- Chrome (latest)
- Firefox (latest)
- Safari (latest)
- Edge (latest)

## License

MIT

## Notes

- This is a production-ready template that can be customized based on specific requirements
- Mock data is used for demonstration purposes - replace with actual API calls
- All components are standalone for better tree-shaking and lazy loading
- The application follows Angular best practices and style guide
