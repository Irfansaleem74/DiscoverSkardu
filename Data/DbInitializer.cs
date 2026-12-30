using DiscoverSkardu.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace DiscoverSkardu.Data;

public static class DbInitializer
{
    public static async Task SeedAsync(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();

        if ((await context.Database.GetPendingMigrationsAsync()).Any())
        {
            await context.Database.MigrateAsync();
        }
        else
        {
            await context.Database.EnsureCreatedAsync();
        }

        // 1. Seed Roles
        string[] roles = { "Admin", "User" };
        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new IdentityRole(role));
            }
        }

        // 2. Seed Users
        var adminEmail = "admin@discoverskardu.pk";
        var adminUser = await userManager.FindByEmailAsync(adminEmail);
        if (adminUser == null)
        {
            adminUser = new ApplicationUser
            {
                UserName = adminEmail,
                Email = adminEmail,
                FullName = "Amina Balti (Platform Admin)",
                Location = "Skardu, Gilgit-Baltistan",
                Bio = "Curating authentic travel experiences, cultural heritage, and community stories across Baltistan.",
                EmailConfirmed = true,
                JoinedAt = DateTime.UtcNow.AddMonths(-6)
            };
            var result = await userManager.CreateAsync(adminUser, "SkarduAdmin@2026");
            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(adminUser, "Admin");
            }
        }

        var travelerEmail = "traveler@discoverskardu.pk";
        var travelerUser = await userManager.FindByEmailAsync(travelerEmail);
        if (travelerUser == null)
        {
            travelerUser = new ApplicationUser
            {
                UserName = travelerEmail,
                Email = travelerEmail,
                FullName = "Zainab Karakoram",
                Location = "Islamabad, Pakistan",
                Bio = "Mountain photographer and high-altitude trekker exploring the hidden valleys of Skardu.",
                EmailConfirmed = true,
                JoinedAt = DateTime.UtcNow.AddMonths(-2)
            };
            var result = await userManager.CreateAsync(travelerUser, "SkarduUser@2026");
            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(travelerUser, "User");
            }
        }

        var localHostEmail = "balti.host@discoverskardu.pk";
        var localHostUser = await userManager.FindByEmailAsync(localHostEmail);
        if (localHostUser == null)
        {
            localHostUser = new ApplicationUser
            {
                UserName = localHostEmail,
                Email = localHostEmail,
                FullName = "Hassan Shigar",
                Location = "Shigar Valley, Skardu",
                Bio = "Local heritage guide and apricot orchard owner welcoming guests to Baltistan.",
                EmailConfirmed = true,
                JoinedAt = DateTime.UtcNow.AddMonths(-3)
            };
            var result = await userManager.CreateAsync(localHostUser, "SkarduUser@2026");
            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(localHostUser, "User");
            }
        }

        // 3. Seed Categories
        if (!await context.Categories.AnyAsync())
        {
            var categories = new List<Category>
            {
                // Destination Categories
                new() { Name = "Lakes & Waterfalls", Slug = "lakes-waterfalls", ModuleType = ModuleType.Destination, Description = "Glacial alpine lakes and cascading mountain waterfalls.", IconClass = "bi-water" },
                new() { Name = "Forts & Heritage", Slug = "forts-heritage", ModuleType = ModuleType.Destination, Description = "Centuries-old royal palaces and historic stone forts.", IconClass = "bi-bank" },
                new() { Name = "Valleys & Plateaus", Slug = "valleys-plateaus", ModuleType = ModuleType.Destination, Description = "High-altitude plains, wildflower meadows, and scenic valleys.", IconClass = "bi-mountains" },
                new() { Name = "Cold Deserts & Dunes", Slug = "cold-deserts-dunes", ModuleType = ModuleType.Destination, Description = "Surreal high-altitude sand dunes framed by snow-capped peaks.", IconClass = "bi-sun" },

                // Business Categories
                new() { Name = "Hotels & Resorts", Slug = "hotels-resorts", ModuleType = ModuleType.Business, Description = "Luxury resorts, heritage palaces, and scenic retreats.", IconClass = "bi-building" },
                new() { Name = "Guest Houses", Slug = "guest-houses", ModuleType = ModuleType.Business, Description = "Warm, family-run Balti stays and mountain lodges.", IconClass = "bi-house-heart" },
                new() { Name = "Restaurants & Cafes", Slug = "restaurants-cafes", ModuleType = ModuleType.Business, Description = "Authentic Balti cuisine, organic apricot cafes, and trout grills.", IconClass = "bi-cup-hot" },
                new() { Name = "Local Shops & Handicrafts", Slug = "local-shops", ModuleType = ModuleType.Business, Description = "Gemstones, handwoven wool, and organic dried apricots.", IconClass = "bi-bag-heart" },
                new() { Name = "Tour Operators & Services", Slug = "tour-operators", ModuleType = ModuleType.Business, Description = "Licensed mountain guides, 4x4 jeep rentals, and expedition planners.", IconClass = "bi-compass" },

                // Culture Categories
                new() { Name = "Traditional Balti Food", Slug = "balti-food", ModuleType = ModuleType.Culture, Description = "Time-honored mountain recipes crafted from local barley, apricot oil, and yak dairy.", IconClass = "bi-egg-fried" },
                new() { Name = "Festivals & Polo", Slug = "festivals-polo", ModuleType = ModuleType.Culture, Description = "High-altitude freestyle polo, harvest celebrations, and folk music.", IconClass = "bi-music-note-beamed" },
                new() { Name = "Heritage & Lifestyle", Slug = "heritage-lifestyle", ModuleType = ModuleType.Culture, Description = "Tibetan-Balti architecture, woodcarving, and hospitable village traditions.", IconClass = "bi-stars" }
            };

            await context.Categories.AddRangeAsync(categories);
            await context.SaveChangesAsync();
        }

        var catLakes = await context.Categories.FirstAsync(c => c.Slug == "lakes-waterfalls");
        var catForts = await context.Categories.FirstAsync(c => c.Slug == "forts-heritage");
        var catValleys = await context.Categories.FirstAsync(c => c.Slug == "valleys-plateaus");
        var catDeserts = await context.Categories.FirstAsync(c => c.Slug == "cold-deserts-dunes");

        var catHotels = await context.Categories.FirstAsync(c => c.Slug == "hotels-resorts");
        var catGuestHouses = await context.Categories.FirstAsync(c => c.Slug == "guest-houses");
        var catRestaurants = await context.Categories.FirstAsync(c => c.Slug == "restaurants-cafes");
        var catShops = await context.Categories.FirstAsync(c => c.Slug == "local-shops");
        var catTours = await context.Categories.FirstAsync(c => c.Slug == "tour-operators");

        var catFood = await context.Categories.FirstAsync(c => c.Slug == "balti-food");
        var catFestivals = await context.Categories.FirstAsync(c => c.Slug == "festivals-polo");
        var catHeritage = await context.Categories.FirstAsync(c => c.Slug == "heritage-lifestyle");

        // 4. Seed Destinations (All 10 required iconic Skardu landmarks)
        if (!await context.Destinations.AnyAsync())
        {
            var destinations = new List<Destination>
            {
                new()
                {
                    Name = "Shangrila Resort",
                    Slug = "shangrila-resort",
                    ShortDescription = "Iconic red-roofed cottages encircling the heart-shaped Lower Kachura Lake, dubbed Heaven on Earth.",
                    Description = "Established in 1983 by Brig. (R) Muhammad Aslam Khan, Shangrila Resort sits along the tranquil shores of Lower Kachura Lake. Surrounded by apricot orchards, weeping willows, and towering Karakoram peaks, its signature red-roofed chalets and lakeside pagoda restaurant offer one of Pakistan's most photographed vistas.",
                    Location = "Kachura Valley, 20 min from Skardu Airport",
                    Altitude = "2,500 m (8,202 ft)",
                    BestTimeToVisit = "April to October",
                    VisitorInfo = "Open daily 8:00 AM – 8:00 PM for day visitors. Entry ticket required for non-residents. Boating and lakeside dining available on site.",
                    TravelTips = "Visit before 9:30 AM for mirror-like reflections on the water and fewer crowds. Combine your visit with Upper Kachura Lake just 15 minutes uphill.",
                    ImageUrl = "/images/destinations/shangrila.jpg",
                    IsFeatured = true,
                    Rating = 4.9m,
                    CategoryId = catLakes.Id
                },
                new()
                {
                    Name = "Upper Kachura Lake",
                    Slug = "upper-kachura-lake",
                    ShortDescription = "A crystal-clear emerald alpine lake tucked behind pine forests and dramatic granite cliffs.",
                    Description = "Untamed and deeply serene, Upper Kachura Lake lies a short scenic drive beyond Shangrila. Its deep turquoise-green waters reach depths of over 70 meters, framed by wild apricot trees and jagged mountain walls. Visitors can enjoy wooden rowboats, fresh trout barbecues by the shore, and peaceful hiking trails.",
                    Location = "Kachura Valley, 30 km from Skardu City",
                    Altitude = "2,550 m (8,366 ft)",
                    BestTimeToVisit = "May to October",
                    VisitorInfo = "Accessible via paved road followed by a short 10-minute walk from the parking area. Boat rides and local tea stalls operate from spring through autumn.",
                    TravelTips = "Wear comfortable walking shoes for the rocky lakeside path and bring a light windbreaker—afternoon breezes off the water can be brisk.",
                    ImageUrl = "/images/destinations/upper-kachura.jpg",
                    IsFeatured = true,
                    Rating = 4.9m,
                    CategoryId = catLakes.Id
                },
                new()
                {
                    Name = "Lower Kachura Lake",
                    Slug = "lower-kachura-lake",
                    ShortDescription = "The serene heart-shaped glacial lake reflecting orchard blossoms and snow-dusted Karakoram ridges.",
                    Description = "Fed by glacial meltwater, Lower Kachura Lake forms the centerpiece of the Kachura basin. In spring, pink and white apricot blossoms line its banks, while autumn transforms the surrounding poplars into vibrant gold. Its calm waters make it ideal for tranquil photography and sunset strolls.",
                    Location = "Lower Kachura, Skardu District",
                    Altitude = "2,500 m (8,202 ft)",
                    BestTimeToVisit = "March to November",
                    VisitorInfo = "Public viewpoints along the outer rim and full lakeside access through Shangrila Resort grounds.",
                    TravelTips = "Spring blossom season (late March to mid-April) and autumn foliage (October) offer extraordinary color contrast.",
                    ImageUrl = "/images/destinations/lower-kachura.jpg",
                    IsFeatured = false,
                    Rating = 4.8m,
                    CategoryId = catLakes.Id
                },
                new()
                {
                    Name = "Deosai National Park",
                    Slug = "deosai-national-park",
                    ShortDescription = "The 'Land of Giants'—the second-highest alpine plateau on Earth, carpeted in wildflowers and home to the Himalayan brown bear.",
                    Description = "Spanning over 3,000 square kilometers at an average elevation of 4,114 meters, Deosai National Park is a breathtaking expanse of rolling green meadows, crystal streams, and snow-rimmed horizons. Every summer, millions of wildflowers bloom across the plateau around Sheosar Lake and Bara Pani, while conservation efforts protect the endangered Himalayan brown bear.",
                    Location = "35 km South of Skardu City (via Sadpara)",
                    Altitude = "4,114 m (13,497 ft)",
                    BestTimeToVisit = "July to September",
                    VisitorInfo = "4x4 vehicle strongly recommended. Park entry fee applies at the Sadpara checkpost. No permanent hotels inside the park; camping is permitted at designated zones like Bara Pani.",
                    TravelTips = "Carry warm layers, sunscreen, and plenty of water even in July—temperatures drop rapidly after sunset and high altitude requires slow pacing.",
                    ImageUrl = "/images/destinations/deosai.jpg",
                    IsFeatured = true,
                    Rating = 5.0m,
                    CategoryId = catValleys.Id
                },
                new()
                {
                    Name = "Satpara Lake",
                    Slug = "satpara-lake",
                    ShortDescription = "A shimmering turquoise glacial lake just minutes from Skardu town, gateway to the Deosai Plains.",
                    Description = "Nestled in a dramatic mountain amphitheater just 9 kilometers from Skardu Bazaar, Satpara Lake supplies fresh water and hydroelectricity to the valley while captivating travelers with its shifting sapphire and turquoise hues. A small rocky island sits in the center of the lake, reachable by boat.",
                    Location = "9 km South of Skardu City",
                    Altitude = "2,636 m (8,648 ft)",
                    BestTimeToVisit = "April to October",
                    VisitorInfo = "Easily reachable by sedan or local taxi in 20 minutes. Motorboats, rowboats, and lakeside viewpoints are available throughout the day.",
                    TravelTips = "Stop at the elevated viewpoint on the road heading toward Deosai for a panoramic view of the entire lake.",
                    ImageUrl = "/images/destinations/satpara-lake.jpg",
                    IsFeatured = true,
                    Rating = 4.8m,
                    CategoryId = catLakes.Id
                },
                new()
                {
                    Name = "Shigar Fort",
                    Slug = "shigar-fort",
                    ShortDescription = "A 17th-century royal palace of the Amacha Dynasty, masterfully restored into a living heritage museum and boutique hotel.",
                    Description = "Built in the 17th century atop a massive boulder known as Fong-Khar ('Palace on the Rock'), Shigar Fort showcases exquisite Balti-Tibetan timber and stone craftsmanship. Restored by the Aga Khan Cultural Service, visitors can tour historic audience halls, wooden verandas, lush royal gardens, and the 14th-century Amburiq Mosque nearby.",
                    Location = "Shigar Valley, 45 min from Skardu",
                    Altitude = "2,300 m (7,546 ft)",
                    BestTimeToVisit = "March to November",
                    VisitorInfo = "Guided heritage tours available daily for non-staying visitors. Overnight heritage suites operated by Serena Hotels.",
                    TravelTips = "Pair your fort tour with a walk through the old Shigar village lanes and a visit to the historic Amburiq Mosque.",
                    ImageUrl = "/images/destinations/shigar-fort.jpg",
                    IsFeatured = true,
                    Rating = 4.9m,
                    CategoryId = catForts.Id
                },
                new()
                {
                    Name = "Khaplu Fort",
                    Slug = "khaplu-fort",
                    ShortDescription = "The 19th-century Yabgo Palace overlooking the Shyok River, blending Balti, Kashmiri, and Ladakhi architecture.",
                    Description = "Known locally as Khaplu Palace, this 1840 royal residence of the Raja of Khaplu stands proudly in the Ghanche district overlooking the Shyok River valley. Its intricately carved cedar balconies, terraced orchards, and serene courtyard offer a window into Baltistan's royal past.",
                    Location = "Khaplu, Ghanche District (2.5 hrs from Skardu)",
                    Altitude = "2,600 m (8,530 ft)",
                    BestTimeToVisit = "April to October",
                    VisitorInfo = "Open for guided day tours and overnight stays. Nearby Chaqchan Mosque (1370 AD) is a 10-minute walk away.",
                    TravelTips = "Stay at least one night in Khaplu to catch golden hour over Masherbrum Peak and explore Chaqchan Mosque at dawn.",
                    ImageUrl = "/images/destinations/khaplu-fort.jpg",
                    IsFeatured = true,
                    Rating = 4.9m,
                    CategoryId = catForts.Id
                },
                new()
                {
                    Name = "Katpana Cold Desert",
                    Slug = "katpana-cold-desert",
                    ShortDescription = "One of the highest cold deserts in the world, where sweeping silver sand dunes meet snow-capped peaks.",
                    Description = "Stretching just outside Skardu Airport, the Katpana Cold Desert is a surreal landscape of wind-sculpted sand dunes flanked by the Indus River and jagged Karakoram mountains. In winter, snow blankets the dunes, creating an unforgettable monochrome wonderland.",
                    Location = "Katpana, 15 min from Skardu City",
                    Altitude = "2,226 m (7,303 ft)",
                    BestTimeToVisit = "Year-round (best May–October & snowy Dec–Feb)",
                    VisitorInfo = "Open access 24/7. Activities include sandboarding, camel/horse rides, ATV quad biking, and stargazing.",
                    TravelTips = "Arrive an hour before sunset for dramatic long shadows across the dunes and stay after dark for crystal-clear Milky Way views.",
                    ImageUrl = "/images/destinations/katpana-desert.jpg",
                    IsFeatured = true,
                    Rating = 4.8m,
                    CategoryId = catDeserts.Id
                },
                new()
                {
                    Name = "Sarfaranga Cold Desert",
                    Slug = "sarfaranga-cold-desert",
                    ShortDescription = "Expansive high-altitude dunes in Shigar Valley famous for the annual Sarfaranga Jeep Rally and paramotoring.",
                    Description = "Located along the Shigar River basin on the way to Shigar Fort, Sarfaranga Cold Desert offers vast golden-silver sand ridges against towering granite walls. It hosts the thrilling Sarfaranga Cold Desert Rally each year alongside cultural polo and paragliding events.",
                    Location = "Shigar Road, 30 min from Skardu",
                    Altitude = "2,300 m (7,546 ft)",
                    BestTimeToVisit = "April to October",
                    VisitorInfo = "Publicly accessible off the main Shigar highway. Jeep safaris, dune bashing, and seasonal festival stalls available.",
                    TravelTips = "Bring sunglasses and a scarf to protect against fine desert winds, especially in the late afternoon.",
                    ImageUrl = "/images/destinations/sarfaranga-desert.jpg",
                    IsFeatured = false,
                    Rating = 4.7m,
                    CategoryId = catDeserts.Id
                },
                new()
                {
                    Name = "Manthokha Waterfall",
                    Slug = "manthokha-waterfall",
                    ShortDescription = "A thunderous 180-foot waterfall plunging down sheer granite cliffs into a lush green valley in Kharmang.",
                    Description = "Tucked inside the scenic Kharmang Valley, Manthokha Waterfall cascades 180 feet down dark vertical rock faces, creating a refreshing mist over emerald pastures and trout fish farms below. It is one of the most invigorating day trips from Skardu.",
                    Location = "Kharmang Valley, 75 km Southeast of Skardu",
                    Altitude = "2,400 m (7,874 ft)",
                    BestTimeToVisit = "May to September",
                    VisitorInfo = "2-hour scenic drive from Skardu along the Indus River. Small entry fee applies; local cafes serve fresh grilled trout on-site.",
                    TravelTips = "Bring a waterproof jacket or poncho if you plan to walk close to the waterfall's spray zone.",
                    ImageUrl = "/images/destinations/manthokha-waterfall.jpg",
                    IsFeatured = true,
                    Rating = 4.8m,
                    CategoryId = catLakes.Id
                }
            };

            await context.Destinations.AddRangeAsync(destinations);
            await context.SaveChangesAsync();
        }

        // 5. Seed Hotels & Local Businesses
        if (!await context.Businesses.AnyAsync())
        {
            var businesses = new List<Business>
            {
                new()
                {
                    Name = "Serena Shigar Fort Heritage Hotel",
                    ShortDescription = "Luxury heritage suites inside a 400-year-old royal Balti fort surrounded by apricot orchards.",
                    Description = "Experience royal Balti hospitality in meticulously restored 17th-century suites. Featuring antique wooden carvings, organic farm-to-table dining, and guided heritage walks through Shigar Valley.",
                    Location = "Shigar Valley, Skardu",
                    ContactPhone = "+92 5815 467101",
                    ContactEmail = "reservations@shigarfort.pk",
                    WebsiteUrl = "https://www.serenahotels.com",
                    PriceRange = "$$$ • Heritage Luxury",
                    ImageUrl = "/images/businesses/shigar-serena.jpg",
                    IsFeatured = true,
                    CategoryId = catHotels.Id
                },
                new()
                {
                    Name = "Shangrila Resort Hotel",
                    ShortDescription = "Iconic lakeside cottages and pagoda dining overlooking Lower Kachura Lake.",
                    Description = "Skardu's most famous resort offering Swiss-style chalets, lakeside gardens, boating access, and panoramic views of the Kachura basin.",
                    Location = "Lower Kachura, Skardu",
                    ContactPhone = "+92 5815 450120",
                    ContactEmail = "stay@shangrilaskardu.pk",
                    PriceRange = "$$$ • Lakeside Resort",
                    ImageUrl = "/images/businesses/shangrila-hotel.jpg",
                    IsFeatured = true,
                    CategoryId = catHotels.Id
                },
                new()
                {
                    Name = "Balti Heritage Guest House",
                    ShortDescription = "Cozy family-run stone & timber lodge with homemade Balti breakfasts and mountain terrace.",
                    Description = "Warm local hospitality in the heart of Skardu. Clean modern rooms, high-speed Wi-Fi, orchard garden seating, and personalized travel advice from local hosts.",
                    Location = "Hussainabad, Skardu City",
                    ContactPhone = "+92 345 5510290",
                    ContactEmail = "hello@baltiheritage.pk",
                    PriceRange = "$ • Boutique Guest House",
                    ImageUrl = "/images/businesses/balti-guesthouse.jpg",
                    IsFeatured = true,
                    CategoryId = catGuestHouses.Id
                },
                new()
                {
                    Name = "Karakoram Apricot Kitchen & Cafe",
                    ShortDescription = "Authentic Balti Mamtu, Chapshoro, apricot soup, and specialty espresso with Indus views.",
                    Description = "A beloved culinary stop in Skardu serving traditional Balti comfort food made with organic local barley, apricot oil, and yak butter alongside freshly brewed coffee.",
                    Location = "Yadgar Chowk, Skardu City",
                    ContactPhone = "+92 312 9874410",
                    ContactEmail = "kitchen@karakoramapricot.pk",
                    PriceRange = "$$ • Authentic Dining",
                    ImageUrl = "/images/businesses/apricot-kitchen.jpg",
                    IsFeatured = true,
                    CategoryId = catRestaurants.Id
                },
                new()
                {
                    Name = "Baltistan Gems & Organic Emporium",
                    ShortDescription = "Ethically sourced Karakoram aquamarine, handwoven Pashmina wool, and sun-dried apricots.",
                    Description = "Family-owned artisan shop supporting local Balti weavers, gemstone cutters, and organic orchard farmers across Skardu and Shigar.",
                    Location = "Naya Bazaar, Skardu",
                    ContactPhone = "+92 333 5128890",
                    ContactEmail = "crafts@baltistangems.pk",
                    PriceRange = "$ - $$ • Local Crafts",
                    ImageUrl = "/images/businesses/gems-shop.jpg",
                    IsFeatured = false,
                    CategoryId = catShops.Id
                },
                new()
                {
                    Name = "K2 Alpine & Jeep Expeditions",
                    ShortDescription = "Licensed 4x4 Deosai safaris, K2 Base Camp treks, and custom Skardu cultural tours.",
                    Description = "Experienced local mountaineers and certified drivers offering safe 4x4 Land Cruisers for Deosai, Khaplu, and Basho Valley, plus full trekking logistics.",
                    Location = "College Road, Skardu City",
                    ContactPhone = "+92 346 8821044",
                    ContactEmail = "expeditions@k2alpine.pk",
                    PriceRange = "$$ • Guided Tours",
                    ImageUrl = "/images/businesses/k2-expeditions.jpg",
                    IsFeatured = true,
                    CategoryId = catTours.Id
                }
            };

            await context.Businesses.AddRangeAsync(businesses);
            await context.SaveChangesAsync();
        }

        // 6. Seed Culture & Food Experiences
        if (!await context.CulturalExperiences.AnyAsync())
        {
            var experiences = new List<CulturalExperience>
            {
                new()
                {
                    Title = "Traditional Balti Mamtu & Apricot Soup (Chuli)",
                    Subtitle = "Steamed mountain dumplings and sweet-savory organic apricot delicacies",
                    Description = "Balti cuisine is crafted to nourish in high-altitude winters. Mamtu—hand-pleated dumplings filled with spiced minced beef, onions, and mountain herbs—are steamed in multi-tiered pots and served with fiery chili-garlic dip. Alongside, Chuli (dried apricot soup) and Prapu (hand-rolled buckwheat noodles with crushed walnuts) showcase the valley's rich harvest.",
                    Highlights = "Hand-pleated Mamtu, Prapu walnut noodles, Chuli apricot soup, and organic apricot kernel oil.",
                    SeasonOrTiming = "Available year-round across Skardu & Shigar",
                    Location = "Skardu City & Shigar Valley",
                    ImageUrl = "/images/culture/balti-food.jpg",
                    IsFeatured = true,
                    CategoryId = catFood.Id
                },
                new()
                {
                    Title = "Balti Butter Tea (Payoo Cha) & Azok Bread",
                    Subtitle = "Salted pink-hued mountain tea paired with stone-baked flatbread",
                    Description = "No guest leaves a Balti home without sharing a steaming cup of Payoo Cha—tea leaves brewed with milk, rock salt, and a touch of yak butter—accompanied by Azok (crispy layered flatbread) or Khurba. It is the quintessential symbol of Balti warmth and hospitality.",
                    Highlights = "Salted Himalayan butter tea, traditional clay-hearth baking, and community tea gatherings.",
                    SeasonOrTiming = "Morning & afternoon hospitality ritual",
                    Location = "Across all Baltistan villages",
                    ImageUrl = "/images/culture/butter-tea.jpg",
                    IsFeatured = true,
                    CategoryId = catFood.Id
                },
                new()
                {
                    Title = "Freestyle Mountain Polo & Sarfaranga Festival",
                    Subtitle = "The 'King of Games' played at 2,300+ meters with traditional folk bands",
                    Description = "In Gilgit-Baltistan, polo is played in its purest, most exhilarating freestyle form—no rules, fierce horsemanship, and live surnai and damal (drum) music echoing off the mountains. Summer tournaments in Shigar and Skardu draw riders and spectators from every valley.",
                    Highlights = "Freestyle polo matches, traditional surnai & drum music, and Sarfaranga desert rally.",
                    SeasonOrTiming = "July – September (Peak Summer Festivals)",
                    Location = "Shigar Polo Ground & Sarfaranga",
                    ImageUrl = "/images/culture/polo-festival.jpg",
                    IsFeatured = true,
                    CategoryId = catFestivals.Id
                },
                new()
                {
                    Title = "Balti-Tibetan Architecture & Woodcarving",
                    Subtitle = "600-year-old mosques, carved cedar balconies, and seismic timber-cribbage walls",
                    Description = "Baltistan's historic structures—from the 14th-century Chaqchan Mosque in Khaplu to the Amburiq Mosque in Shigar—fuse Tibetan, Kashmiri, and Central Asian artistry. Interlocking cedar beams and dry-stone masonry were engineered centuries ago to withstand Himalayan earthquakes.",
                    Highlights = "Chaqchan Mosque (1370 AD), Amburiq Mosque, hand-carved floral pinjra lattice screens.",
                    SeasonOrTiming = "Year-round heritage exploration",
                    Location = "Khaplu & Shigar Valleys",
                    ImageUrl = "/images/culture/balti-architecture.jpg",
                    IsFeatured = true,
                    CategoryId = catHeritage.Id
                },
                new()
                {
                    Title = "Apricot Harvest & Traditional Village Lifestyle",
                    Subtitle = "Sun-drying golden apricots on stone rooftops beneath Karakoram peaks",
                    Description = "Skardu is renowned for producing some of the sweetest organic apricots on Earth. Each July and August, village rooftops turn bright orange as families dry apricots for winter, press golden kernel oil, and celebrate the harvest with folk songs and communal feasts.",
                    Highlights = "Rooftop apricot drying, organic oil pressing, and warm homestay interactions.",
                    SeasonOrTiming = "Late June – August (Harvest Season)",
                    Location = "Hussainabad, Shigar & Khaplu villages",
                    ImageUrl = "/images/culture/apricot-harvest.jpg",
                    IsFeatured = false,
                    CategoryId = catHeritage.Id
                }
            };

            await context.CulturalExperiences.AddRangeAsync(experiences);
            await context.SaveChangesAsync();
        }

        // 7. Seed Sample Community Submissions
        if (!await context.CommunitySubmissions.AnyAsync() && travelerUser != null && localHostUser != null)
        {
            var submissions = new List<CommunitySubmission>
            {
                new()
                {
                    SubmissionType = ModuleType.Destination,
                    Title = "Basho Valley Pine Meadows",
                    Description = "A serene forested alpine valley perched high above the Indus River, featuring crystal streams, lush pine groves, and panoramic views of Skardu's snow peaks.",
                    Location = "Basho Valley, 45 km West of Skardu",
                    CategoryId = catValleys.Id,
                    BestTimeToVisit = "June to September",
                    VisitorInfo = "Accessible via 4x4 jeep from Skardu (approx. 2 hours). Ideal for day picnics and overnight camping.",
                    TravelTips = "Hire a local 4x4 driver familiar with the steep mountain switchbacks.",
                    ImageUrl = "/images/destinations/deosai.jpg",
                    Status = SubmissionStatus.Pending,
                    SubmittedByUserId = travelerUser.Id,
                    SubmittedAt = DateTime.UtcNow.AddDays(-2)
                },
                new()
                {
                    SubmissionType = ModuleType.Business,
                    Title = "Shigar Orchard Homestay",
                    Description = "Authentic stone cottage nestled inside a 100-year-old apricot orchard offering home-cooked Balti meals and guided village walks.",
                    Location = "Old Shigar Village, Skardu",
                    CategoryId = catGuestHouses.Id,
                    ContactPhone = "+92 344 5590123",
                    ContactEmail = "stay@shigarorchard.pk",
                    PriceRange = "$ • PKR 6,500 / night",
                    ImageUrl = "/images/businesses/balti-guesthouse.jpg",
                    Status = SubmissionStatus.Approved,
                    AdminNotes = "Verified local host and authentic listing.",
                    SubmittedByUserId = localHostUser.Id,
                    SubmittedAt = DateTime.UtcNow.AddDays(-5),
                    ReviewedAt = DateTime.UtcNow.AddDays(-4),
                    ReviewedByUserId = adminUser?.Id
                }
            };

            await context.CommunitySubmissions.AddRangeAsync(submissions);
            await context.SaveChangesAsync();
        }
    }
}
