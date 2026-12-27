namespace CurrencyConverterApp.Services
{
    /// <summary>
    /// خدمات جلسة استخدام واحدة. تُنشأ جلسة جديدة بعد كل تسجيل دخول،
    /// فتبدأ المفضلة فارغة بينما يبقى أرشيف الأسعار محملاً.
    /// </summary>
    public class AppSession
    {
        public AppSession(RateArchive archive)
        {
            Archive = archive;
            Converter = new CurrencyConverter();
            Favorites = new FavoritesService();
            History = new HistoryService(archive);
        }

        public RateArchive Archive { get; private set; }
        public ICurrencyConverter Converter { get; private set; }
        public FavoritesService Favorites { get; private set; }
        public HistoryService History { get; private set; }
    }
}
