# TasteLab

TasteLab is a nutrition and wellness web app: browse healthy recipes by category, keep a grocery list, and track daily health goals in one place.

## What it does

| Page | What works today |
|---|---|
| **Welcome / Login** | Landing page; sign in with any email + password (demo login, stored in `localStorage`) |
| **Home** | Dashboard with featured recipes and quick links |
| **Recipes** | Recipe list with search and diet filters; recipe detail with ingredients, steps and nutrition |
| **Categories** | Recipes grouped by category (breakfast, lunch, dinner, desserts, snacks, salads) |
| **Grocery List** | Add, check off and delete items |
| **Wellness** | Health goals checklist, daily tracker, wellness stats and activity log |
| **Profile** | Edit name and dietary preferences |

Data resets when you clear the browser's site data.

## Tech stack

- React 18 + TypeScript
- Vite
- Tailwind CSS
- React Router
- lucide-react icons

`src/backend/` is **not** a backend: `api.ts` and `server.js` are in-browser mock APIs that read and write `localStorage`, written so a real API can replace them later.

## Run it locally

Requires Node.js 18 or newer.

```bash
git clone https://github.com/Samija123/TasteLab.git
cd TasteLab
npm install
npm run dev
```

Open the URL Vite prints (usually http://localhost:5173) and sign in with any email and password.

Other scripts:

```bash
npm run build     # type-check and build to dist/
npm run preview   # serve the production build
npm run lint
```

Recipe photos load from Unsplash, so they need an internet connection.

## Tests

`tests/` holds early Playwright UI tests. They are not wired into `package.json` yet; to try them:

```bash
npm install -D @playwright/test
npx playwright install
npx playwright test
```

The tests in `tests/tests/backend/` mock HTTP endpoints that the app does not call yet.

## Project structure

```
src/
  pages/        one component per route (Home, Recipes, Wellness, ...)
  components/   Navbar, Footer, Layout
  context/      AuthContext (demo login)
  backend/      in-browser mock API over localStorage
  routes.tsx    route table
tests/          Playwright specs
```

## Planned

These were in the original project plan and are **not built yet**:

- Node.js API and SQL database (PostgreSQL or MySQL) for real accounts and saved data
- Weekly meal planner
- Grocery list generated automatically from chosen recipes
- Ingredient substitution suggestions
- Goal progress charts based on real tracked data

## More screenshots

**Demo**
![Demo](docs/screenshots/image.png)

**Home**
![Home](docs/screenshots/image-1.png)
![Home](docs/screenshots/image-2.png)
![Home](docs/screenshots/image-3.png)

**Recipes**
![Recipes](docs/screenshots/image-4.png)
![Recipes](docs/screenshots/image-5.png)
![Recipes](docs/screenshots/image-6.png)

**Categories**
![Categories](docs/screenshots/image-7.png)

**Grocery list**
![Grocery list](docs/screenshots/image-8.png)

**Wellness**
![Wellness](docs/screenshots/image-9.png)

**Profile**
![Profile](docs/screenshots/image-10.png)
