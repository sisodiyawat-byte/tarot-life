namespace tarotlife.web.ViewModels;

public sealed class HomePageViewModel
{
    public required IReadOnlyList<NavItemViewModel> HeaderNavigation { get; init; }
    public required HeroSectionViewModel Hero { get; init; }
    public required IReadOnlyList<ServiceCardViewModel> ServiceCards { get; init; }
    public required IReadOnlyList<ProcessStepViewModel> ProcessSteps { get; init; }
    public required IReadOnlyList<TestimonialViewModel> Testimonials { get; init; }
    public required IReadOnlyList<FaqItemViewModel> FaqItems { get; init; }
    public required IReadOnlyList<FooterLinkViewModel> FooterLinks { get; init; }
}

public sealed class NavItemViewModel
{
    public required string Label { get; init; }
    public required string Url { get; init; }
}

public sealed class HeroSectionViewModel
{
    public required string Eyebrow { get; init; }
    public required string Heading { get; init; }
    public required string Description { get; init; }
    public required string PrimaryActionLabel { get; init; }
    public required string PrimaryActionUrl { get; init; }
    public required string SecondaryActionLabel { get; init; }
    public required string SecondaryActionUrl { get; init; }
}

public sealed class ServiceCardViewModel
{
    public required string Title { get; init; }
    public required string Description { get; init; }
    public required string SessionLength { get; init; }
    public required string PriceLabel { get; init; }
}

public sealed class ProcessStepViewModel
{
    public required string StepNumber { get; init; }
    public required string Title { get; init; }
    public required string Description { get; init; }
}

public sealed class TestimonialViewModel
{
    public required string Name { get; init; }
    public required string Quote { get; init; }
}

public sealed class FaqItemViewModel
{
    public required string Question { get; init; }
    public required string Answer { get; init; }
}

public sealed class FooterLinkViewModel
{
    public required string Label { get; init; }
    public required string Url { get; init; }
}
