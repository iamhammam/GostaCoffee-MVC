using GostaCoffee.Web.Models;
using Microsoft.EntityFrameworkCore;

namespace GostaCoffee.Web.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options) { }

    public DbSet<MenuItem> MenuItems => Set<MenuItem>();
    public DbSet<Branch> Branches => Set<Branch>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();
    public DbSet<Coupon> Coupons => Set<Coupon>();
    public DbSet<Post> Posts => Set<Post>();
    public DbSet<StaffUser> StaffUsers => Set<StaffUser>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Coupon>()
            .HasIndex(c => c.Code)
            .IsUnique();

        modelBuilder.Entity<StaffUser>()
            .HasIndex(u => u.Username)
            .IsUnique();

        modelBuilder.Entity<Branch>().HasData(
            new Branch { Id = 1, Name = "فرع شارع الجيش", Subtitle = "الفرع الرئيسي · 01", Address = "شارع الجيش الرئيسي — مقابل مجمع الدوائر وبالقرب من الإشارة الضوئية المركزية، الزرقاء.", WorkingHours = "يومياً: 7:30 صباحاً – 1:00 بعد منتصف الليل", MapUrl = "https://maps.google.com/?q=Al+Jaish+Street+Zarqa+Jordan" },
            new Branch { Id = 2, Name = "فرع شارع الكرامة", Subtitle = "الوسط التجاري · 02", Address = "شارع الكرامة — بجانب البنوك والمراكز التجارية في قلب مدينة الزرقاء.", WorkingHours = "يومياً: 8:00 صباحاً – 12:30 منتصف الليل", MapUrl = "https://maps.google.com/?q=Al+Karameh+Street+Zarqa+Jordan" },
            new Branch { Id = 3, Name = "فرع الزرقاء الجديدة", Subtitle = "لاونج وتراس · 03", Address = "الزرقاء الجديدة — شارع 36، بالقرب من دوار البتراوي والمطاعم الحديثة.", WorkingHours = "يومياً: 8:30 صباحاً – 2:00 بعد منتصف الليل", MapUrl = "https://maps.google.com/?q=New+Zarqa+Street+36+Zarqa+Jordan" }
        );

        modelBuilder.Entity<MenuItem>().HasData(
            new MenuItem { Id = "h1", Category = "hot", CategoryLabel = "الساخن", Name = "إسبريسو دبل", Description = "جرعة إسبريسو مركزة من بن جوستا المحمص طازجاً بكريما ذهبية.", Price = 1.50m, Badge = "كلاسيك" },
            new MenuItem { Id = "h2", Category = "hot", CategoryLabel = "الساخن", Name = "سبانيش لاتيه ساخن", Description = "إسبريسو جوستا مع الحليب المكثف المحلى والحليب المبخر.", Price = 2.50m, Badge = "الأكثر طلباً" },
            new MenuItem { Id = "h3", Category = "hot", CategoryLabel = "الساخن", Name = "كابتشينو", Description = "توازن مثالي بين الإسبريسو والحليب المبخر برغوة كثيفة.", Price = 2.00m },
            new MenuItem { Id = "h4", Category = "hot", CategoryLabel = "الساخن", Name = "فلات وايت", Description = "جرعة ريستريتو مزدوجة مع طبقة ناعمة من الحليب المخملي.", Price = 2.25m },
            new MenuItem { Id = "h5", Category = "hot", CategoryLabel = "الساخن", Name = "تركش كوفي", Description = "قهوة تركية مطحونة ناعماً محضرة على نار هادئة.", Price = 1.50m },
            new MenuItem { Id = "i1", Category = "iced", CategoryLabel = "الآيس كوفي", Name = "آيس سبانيش لاتيه", Description = "توقيع جوستا البارد: إسبريسو طازج مع حليب مكثف وثلج كريستالي.", Price = 2.75m, Badge = "توقيع جوستا" },
            new MenuItem { Id = "i2", Category = "iced", CategoryLabel = "الآيس كوفي", Name = "آيس كراميل ماكياتو", Description = "طبقات الحليب البارد والإسبريسو مع صوص الكراميل المملح.", Price = 2.75m },
            new MenuItem { Id = "i3", Category = "iced", CategoryLabel = "الآيس كوفي", Name = "كولد برو جوستا", Description = "قهوة مقطرة على البارد لمدة 18 ساعة لحلاوة طبيعية.", Price = 2.75m, Badge = "18 ساعة" },
            new MenuItem { Id = "i4", Category = "iced", CategoryLabel = "الآيس كوفي", Name = "آيس أمريكانو", Description = "انتعاش الإسبريسو المثلج بنكهة تحميص واضحة.", Price = 2.00m },
            new MenuItem { Id = "s1", Category = "smoothies", CategoryLabel = "السموذي والموهيتو", Name = "موهيتو باشن فروت", Description = "باشن فروت استوائي مع أوراق النعناع الطازج والليمون والصودا.", Price = 2.50m, Badge = "منعش" },
            new MenuItem { Id = "s2", Category = "smoothies", CategoryLabel = "السموذي والموهيتو", Name = "موهيتو فراولة ونعناع", Description = "فراولة طبيعية مع النعناع الأخضر والليمون المثلج.", Price = 2.50m },
            new MenuItem { Id = "s3", Category = "smoothies", CategoryLabel = "السموذي والموهيتو", Name = "سموذي مانجو طبيعي", Description = "مانجو طبيعي كثيف ومثلج بطعم استوائي غني.", Price = 2.75m },
            new MenuItem { Id = "m1", Category = "milkshakes", CategoryLabel = "الميلك شيك", Name = "ميلك شيك لوتس", Description = "آيس كريم فانيلا مخفوق مع زبدة وبسكويت اللوتس المكرمل.", Price = 3.00m, Badge = "مميز" },
            new MenuItem { Id = "m2", Category = "milkshakes", CategoryLabel = "الميلك شيك", Name = "ميلك شيك فستق حلبي", Description = "كريمة الفستق الحلبي الفاخرة مع رشة فستق محمص.", Price = 3.25m },
            new MenuItem { Id = "m3", Category = "milkshakes", CategoryLabel = "الميلك شيك", Name = "ميلك شيك أوريو", Description = "كريمة الفانيلا الغنية مع قطع بسكويت الأوريو المقرمشة.", Price = 2.75m },
            new MenuItem { Id = "d1", Category = "desserts", CategoryLabel = "الحلويات", Name = "سان سيباستيان تشيز كيك", Description = "تشيز كيك إسبانية مخبوزة بقوام كريمي مع صوص شوكولاتة بلجيكية.", Price = 3.25m, Badge = "الأكثر مبيعاً" },
            new MenuItem { Id = "d2", Category = "desserts", CategoryLabel = "الحلويات", Name = "مولتن كيك دافئ", Description = "كيك الشوكولاتة بقلب شوكولاتة سائل يقدم مع آيس كريم فانيلا.", Price = 3.00m },
            new MenuItem { Id = "d3", Category = "desserts", CategoryLabel = "الحلويات", Name = "كوكيز دبل شوكليت", Description = "كوكيز طري ومقرمش بقطع الشوكولاتة الداكنة المذابة.", Price = 1.75m }
        );

        modelBuilder.Entity<StaffUser>().HasData(
            new StaffUser { Id = 1, FullName = "مدير النظام", Username = "admin", PasswordHash = "admin123", Role = "Admin", CanManageOrders = true, CanPublishPosts = true, CanEditPrices = true },
            new StaffUser { Id = 2, FullName = "باريستا تجريبي", Username = "barista", PasswordHash = "1234", Role = "Staff", CanManageOrders = true, CanPublishPosts = false, CanEditPrices = false }
        );
    }
}
