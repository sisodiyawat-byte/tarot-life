using tarotlife.web.ViewModels;

namespace tarotlife.web.Services;

public sealed class SiteContentService
{
    public HomePageViewModel GetHomePage()
    {
        return new HomePageViewModel
        {
            WorkflowAudit = new WorkflowAuditViewModel
            {
                DesignReference = "https://xd.adobe.com/view/0a2c5701-b2c0-4fb5-9581-ac480aaac8dd-5f7f/grid",
                FlowReference = "https://xd.adobe.com/view/0a2c5701-b2c0-4fb5-9581-ac480aaac8dd-5f7f/flow/",
                ExampleReference = "https://xd.adobe.com/view/0a2c5701-b2c0-4fb5-9581-ac480aaac8dd-5f7f/",
                DetectedPages =
                [
                    new DetectedPageViewModel { Label = "Chat With Experts", Url = "https://www.yourtarotlife.com/tarot-readers/" },
                    new DetectedPageViewModel { Label = "Daily Horoscope", Url = "https://www.yourtarotlife.com/horoscope/daily-horoscope/" },
                    new DetectedPageViewModel { Label = "Free Tarot Reading", Url = "https://www.yourtarotlife.com/tarot-reading/" },
                    new DetectedPageViewModel { Label = "Birth Chart", Url = "https://www.yourtarotlife.com/birth-chart/" },
                    new DetectedPageViewModel { Label = "Love Compatibility", Url = "https://www.yourtarotlife.com/love-compatibility/" },
                    new DetectedPageViewModel { Label = "Timeline", Url = "https://www.yourtarotlife.com/timeline/" },
                    new DetectedPageViewModel { Label = "Blog", Url = "https://www.yourtarotlife.com/blog/" },
                    new DetectedPageViewModel { Label = "About Us", Url = "https://www.yourtarotlife.com/about-us/" },
                    new DetectedPageViewModel { Label = "Contact Us", Url = "https://www.yourtarotlife.com/contact-us/" },
                    new DetectedPageViewModel { Label = "FAQs", Url = "https://www.yourtarotlife.com/faqs/" }
                ]
            },
            HeaderNavigation =
            [
                new NavItemViewModel { Label = "Experts", Url = "#experts" },
                new NavItemViewModel { Label = "Client Stories", Url = "#stories" },
                new NavItemViewModel { Label = "Platform Guide", Url = "#platform-guide" },
                new NavItemViewModel { Label = "Why Tarot Life", Url = "#why" },
                new NavItemViewModel { Label = "Footer Links", Url = "#links" }
            ],
            Hero = new HeroSectionViewModel
            {
                Badge = "Tarot reading in just $0.25",
                Heading = "Start your reading with top tarot experts.",
                SubHeading = "Connect through chat or call and receive practical, clarity-first guidance for love, career, and personal growth.",
                PrimaryActionLabel = "Start now",
                PrimaryActionUrl = "https://www.yourtarotlife.com/tarot-readers/",
                SecondaryActionLabel = "View detected pages",
                SecondaryActionUrl = "#workflow"
            },
            Experts =
            [
                new ExpertCardViewModel { Name = "Aady R", Reviews = "155 reviews", PortraitUrl = "https://cdntl.yourtarotlife.com/tarotlife/expert/thumb/32b1890c-b532-4aaf-9203-32fad620ef8c.png" },
                new ExpertCardViewModel { Name = "Shanu K", Reviews = "364 reviews", PortraitUrl = "https://cdntl.yourtarotlife.com/tarotlife/expert/thumb/e2afcb28-3b3e-4a46-95e7-dae0cf5a2798.png" },
                new ExpertCardViewModel { Name = "Nahida", Reviews = "1217 reviews", PortraitUrl = "https://cdntl.yourtarotlife.com/tarotlife/expert/thumb/ea7448ed-9238-4ee0-ab5e-2dc852f57349.png" },
                new ExpertCardViewModel { Name = "Tarot Mansi", Reviews = "6130 reviews", PortraitUrl = "https://cdntl.yourtarotlife.com/tarotlife/expert/thumb/217dda00-d546-47e9-881e-7346ebceebde.png" },
                new ExpertCardViewModel { Name = "Delia Rose", Reviews = "1212 reviews", PortraitUrl = "https://cdntl.yourtarotlife.com/tarotlife/expert/thumb/9872ff11-22c5-409b-a635-0f1e34d9dc9e.png" },
                new ExpertCardViewModel { Name = "Love Expert", Reviews = "1212 reviews", PortraitUrl = "https://cdntl.yourtarotlife.com/tarotlife/expert/thumb/6abb9122-38d6-4aa2-8b8d-06ef628a8fe8.png" },
                new ExpertCardViewModel { Name = "Tarot Renato", Reviews = "1212 reviews", PortraitUrl = "https://cdntl.yourtarotlife.com/tarotlife/expert/thumb/dd8060e3-a7d2-4f19-aaac-ddeddaf42cad.png" },
                new ExpertCardViewModel { Name = "Tarot Shree", Reviews = "16507 reviews", PortraitUrl = "https://cdntl.yourtarotlife.com/tarotlife/expert/thumb/c5474483-236d-4338-8c6d-6ca9e5d69ff6.png" },
                new ExpertCardViewModel { Name = "Kira", Reviews = "101 reviews", PortraitUrl = "https://cdntl.yourtarotlife.com/tarotlife/expert/thumb/0f5e476d-4004-4e5d-b31d-25f12e917bcb.png" }
            ],
            Stories =
            [
                new StoryCardViewModel
                {
                    Name = "Arjun Gupta",
                    Quote = "I was confused after a sudden breakup and needed immediate clarity. The guidance gave me structure and calmness.",
                    PortraitUrl = "https://cdntl.yourtarotlife.com/tarotlife/hor/testimonials/videothumb/arjun_gupta.png"
                },
                new StoryCardViewModel
                {
                    Name = "Anika Patel",
                    Quote = "The session helped me recognize patterns in my relationship and make practical decisions with confidence.",
                    PortraitUrl = "https://cdntl.yourtarotlife.com/tarotlife/hor/testimonials/videothumb/anika_patel.png"
                },
                new StoryCardViewModel
                {
                    Name = "Isabella Green",
                    Quote = "Clear, direct answers and no unnecessary upsell. I appreciated the honesty and pace of the consultation.",
                    PortraitUrl = "https://cdntl.yourtarotlife.com/tarotlife/hor/testimonials/pic/isabellagreen.png"
                },
                new StoryCardViewModel
                {
                    Name = "Andrew Wright",
                    Quote = "Useful insights for my current decisions. The platform experience was smooth from booking to completion.",
                    PortraitUrl = "https://cdntl.yourtarotlife.com/tarotlife/hor/testimonials/pic/andrewwright.png"
                },
                new StoryCardViewModel
                {
                    Name = "Christopher Taylor",
                    Quote = "The reading felt accurate and gave me clear next steps. I now return whenever I need perspective.",
                    PortraitUrl = "https://cdntl.yourtarotlife.com/tarotlife/hor/testimonials/pic/christopher_taylor.png"
                }
            ],
            WhyChooseCards =
            [
                new FeatureCardViewModel
                {
                    Title = "Verified experts",
                    Description = "Profiles are curated to maintain consistency, trust, and service quality."
                },
                new FeatureCardViewModel
                {
                    Title = "Multiple consultation modes",
                    Description = "Book a chat, call, or scheduled session based on your preference."
                },
                new FeatureCardViewModel
                {
                    Title = "Privacy-first experience",
                    Description = "Personal details remain protected so you can focus on guidance with confidence."
                }
            ],
            FooterColumns =
            [
                new FooterColumnViewModel
                {
                    Heading = "Policy",
                    Links =
                    [
                        new FooterLinkViewModel { Label = "Privacy Policy", Url = "https://www.yourtarotlife.com/privacy-policy/" },
                        new FooterLinkViewModel { Label = "Terms Of Use", Url = "https://www.yourtarotlife.com/terms-conditions/" },
                        new FooterLinkViewModel { Label = "Refund & Cancellation", Url = "https://www.yourtarotlife.com/refund-policy/" },
                        new FooterLinkViewModel { Label = "Disclaimer", Url = "https://www.yourtarotlife.com/disclaimer/" },
                        new FooterLinkViewModel { Label = "Cookie Policy", Url = "https://www.yourtarotlife.com/cookie-policy/" },
                        new FooterLinkViewModel { Label = "EULA", Url = "https://www.yourtarotlife.com/eula/" }
                    ]
                },
                new FooterColumnViewModel
                {
                    Heading = "Useful Links",
                    Links =
                    [
                        new FooterLinkViewModel { Label = "Tarot", Url = "https://www.yourtarotlife.com/tarot-reading/" },
                        new FooterLinkViewModel { Label = "About Us", Url = "https://www.yourtarotlife.com/about-us/" },
                        new FooterLinkViewModel { Label = "Contact Us", Url = "https://www.yourtarotlife.com/contact-us/" },
                        new FooterLinkViewModel { Label = "Blog", Url = "https://www.yourtarotlife.com/blog/" },
                        new FooterLinkViewModel { Label = "FAQs", Url = "https://www.yourtarotlife.com/faqs/" },
                        new FooterLinkViewModel { Label = "Expert Registration", Url = "https://registration.yourtarotlife.com/" },
                        new FooterLinkViewModel { Label = "Expert Login", Url = "https://expert.yourtarotlife.com/" }
                    ]
                }
            ]
        };
    }
}
