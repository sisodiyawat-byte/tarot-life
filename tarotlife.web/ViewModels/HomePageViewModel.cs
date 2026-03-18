namespace tarotlife.web.ViewModels;

public sealed class HomePageViewModel
{
    public required WorkflowAuditViewModel WorkflowAudit { get; init; }
    public required IReadOnlyList<NavItemViewModel> HeaderNavigation { get; init; }
    public required HeroSectionViewModel Hero { get; init; }
    public required IReadOnlyList<ExpertCardViewModel> Experts { get; init; }
    public required IReadOnlyList<StoryCardViewModel> Stories { get; init; }
    public required IReadOnlyList<FeatureCardViewModel> WhyChooseCards { get; init; }
    public required IReadOnlyList<FooterColumnViewModel> FooterColumns { get; init; }
}

public sealed class WorkflowAuditViewModel
{
    public required string DesignReference { get; init; }
    public required string FlowReference { get; init; }
    public required string ExampleReference { get; init; }
    public required IReadOnlyList<DetectedPageViewModel> DetectedPages { get; init; }
}

public sealed class DetectedPageViewModel
{
    public required string Label { get; init; }
    public required string Url { get; init; }
}

public sealed class NavItemViewModel
{
    public required string Label { get; init; }
    public required string Url { get; init; }
}

public sealed class HeroSectionViewModel
{
    public required string Badge { get; init; }
    public required string Heading { get; init; }
    public required string SubHeading { get; init; }
    public required string PrimaryActionLabel { get; init; }
    public required string PrimaryActionUrl { get; init; }
    public required string SecondaryActionLabel { get; init; }
    public required string SecondaryActionUrl { get; init; }
}

public sealed class ExpertCardViewModel
{
    public required string Name { get; init; }
    public required string Reviews { get; init; }
    public required string PortraitUrl { get; init; }
}

public sealed class StoryCardViewModel
{
    public required string Name { get; init; }
    public required string Quote { get; init; }
    public required string PortraitUrl { get; init; }
}

public sealed class FeatureCardViewModel
{
    public required string Title { get; init; }
    public required string Description { get; init; }
}

public sealed class FooterColumnViewModel
{
    public required string Heading { get; init; }
    public required IReadOnlyList<FooterLinkViewModel> Links { get; init; }
}

public sealed class FooterLinkViewModel
{
    public required string Label { get; init; }
    public required string Url { get; init; }
}
