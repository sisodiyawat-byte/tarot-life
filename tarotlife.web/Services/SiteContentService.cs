using tarotlife.web.ViewModels;

namespace tarotlife.web.Services;

public sealed class SiteContentService
{
    public HomePageViewModel GetHomePage()
    {
        return new HomePageViewModel
        {
            HeaderNavigation =
            [
                new NavItemViewModel { Label = "Home", Url = "#top" },
                new NavItemViewModel { Label = "Consultations", Url = "#consultations" },
                new NavItemViewModel { Label = "How It Works", Url = "#process" },
                new NavItemViewModel { Label = "Testimonials", Url = "#testimonials" },
                new NavItemViewModel { Label = "FAQ", Url = "#faq" },
                new NavItemViewModel { Label = "Contact", Url = "#contact" }
            ],
            Hero = new HeroSectionViewModel
            {
                Eyebrow = "Personalized guidance online",
                Heading = "Clarity-focused consultation sessions designed around your questions.",
                Description = "Book trusted card and life-guidance sessions with experienced advisors. Flexible timing, private calls, and practical takeaways.",
                PrimaryActionLabel = "Book a session",
                PrimaryActionUrl = "#consultations",
                SecondaryActionLabel = "Explore process",
                SecondaryActionUrl = "#process"
            },
            ServiceCards =
            [
                new ServiceCardViewModel
                {
                    Title = "Quick clarity consultation",
                    Description = "A focused session for one main topic with concise guidance and next-step recommendations.",
                    SessionLength = "15 Minutes",
                    PriceLabel = "From $19"
                },
                new ServiceCardViewModel
                {
                    Title = "In-depth life consultation",
                    Description = "A complete session that reviews multiple areas such as relationships, career, and personal growth.",
                    SessionLength = "30 Minutes",
                    PriceLabel = "From $35"
                },
                new ServiceCardViewModel
                {
                    Title = "Priority expert session",
                    Description = "A premium consultation with expanded time for deeper discussion and actionable guidance.",
                    SessionLength = "45 Minutes",
                    PriceLabel = "From $59"
                }
            ],
            ProcessSteps =
            [
                new ProcessStepViewModel
                {
                    StepNumber = "01",
                    Title = "Choose your advisor",
                    Description = "Review profiles and pick the specialist style that fits your needs."
                },
                new ProcessStepViewModel
                {
                    StepNumber = "02",
                    Title = "Select your session",
                    Description = "Pick a consultation format and a convenient time slot."
                },
                new ProcessStepViewModel
                {
                    StepNumber = "03",
                    Title = "Join and receive guidance",
                    Description = "Attend your online session and leave with practical clarity."
                }
            ],
            Testimonials =
            [
                new TestimonialViewModel
                {
                    Name = "Nina P.",
                    Quote = "The consultation was warm, direct, and incredibly useful for my next career move."
                },
                new TestimonialViewModel
                {
                    Name = "Karan S.",
                    Quote = "I appreciated how clear the expert was. The session helped me make a confident decision."
                },
                new TestimonialViewModel
                {
                    Name = "Emma L.",
                    Quote = "Simple booking, professional advisor, and very practical recommendations."
                }
            ],
            FaqItems =
            [
                new FaqItemViewModel
                {
                    Question = "How do online consultations work?",
                    Answer = "After booking, you receive session details and join through the selected channel at the scheduled time."
                },
                new FaqItemViewModel
                {
                    Question = "Can I choose a specific expert?",
                    Answer = "Yes. You can browse available advisors and book with the one that matches your preferences."
                },
                new FaqItemViewModel
                {
                    Question = "Are sessions private?",
                    Answer = "Yes. Your consultation details remain private and are used only for the service experience."
                }
            ],
            FooterLinks =
            [
                new FooterLinkViewModel { Label = "Privacy Policy", Url = "#" },
                new FooterLinkViewModel { Label = "Terms & Conditions", Url = "#" },
                new FooterLinkViewModel { Label = "Refund Policy", Url = "#" },
                new FooterLinkViewModel { Label = "Contact Support", Url = "#contact" }
            ]
        };
    }
}
