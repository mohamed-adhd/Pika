# Deploy the Pika website

The repository root contains the Pika product website, built with Vite. When importing this repository into Vercel, leave the project root at `/`; Vercel detects Vite from the root `package.json`. The production build command is `npm run build`, and Vite writes the static site to `dist`.

The Vercel project hosts the marketing website only. The Avalonia desktop client and TCP relay server are separate applications and need their own builds and hosting. Download links point to GitHub Releases; publish platform installers there when they are ready.
