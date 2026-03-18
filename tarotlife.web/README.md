# tarotlife.web

## Workflow notes

1. Attempted to inspect Adobe XD and the reference website for exact content extraction.
2. Network restrictions blocked direct retrieval in this environment.
3. Created a structured ASP.NET Core 8 MVC implementation with reusable view models and a content service that can be populated with final content once source access is available.
4. Built a responsive homepage composition with these sections:
   - Header navigation
   - Hero block
   - Consultation cards
   - Process steps
   - Testimonials
   - FAQ
   - Footer links

## Architecture

- `Services/SiteContentService.cs`: central content orchestration for homepage sections.
- `ViewModels/HomePageViewModel.cs`: strongly typed contracts for each section.
- `Views/Home/Index.cshtml`: section-based view composition.
- `wwwroot/css/site.css`: responsive layout and visual system.
