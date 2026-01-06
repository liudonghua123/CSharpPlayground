# CSharpPlayground

This is a Blazor WebAssembly application that is automatically deployed to GitHub Pages on every push to any branch.

## GitHub Pages Deployment

This project is configured with GitHub Actions to automatically deploy to GitHub Pages. The deployment happens whenever code is pushed to any branch. The deployed site can be accessed at:

`https://<your-username>.github.io/<repository-name>/`

## Project Structure

This is a Blazor WebAssembly project with the following key files:
- `Program.cs` - Application startup configuration
- `App.razor` - Main application component
- `wwwroot/index.html` - Main HTML page with base href configured for GitHub Pages
- `_Imports.razor` - Global imports for Razor files
- `Pages/` - Contains page components
- `Layout/` - Contains layout components
- `Services/` - Contains services like CSharpCompilerService

## GitHub Actions Workflow

The deployment is handled by the workflow file at `.github/workflows/publish-to-gh-pages.yml` which:
1. Sets up .NET 9.0
2. Restores dependencies
3. Builds the project
4. Publishes the Blazor WebAssembly app
5. Deploys the output to the `gh-pages` branch

## Local Development

To run this application locally:
1. Ensure you have the .NET 9.0 SDK installed
2. Run `dotnet run` or `dotnet watch` from the project directory
3. The application will start at `https://localhost:5001` or `http://localhost:5000`

## Notes

- The `<base href="./" />` tag in `wwwroot/index.html` is required for the app to work correctly on GitHub Pages subdirectories
- The deployment uses an orphaned `gh-pages` branch to store the static files