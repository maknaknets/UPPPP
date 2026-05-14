using WpfApp5.models;

namespace WpfApp5
{
    public static class Core
    {
        // Убедись, что имя сущности совпадает с тем, что сгенерировал EDMX
        public static AbbasovUPEntities DB = new AbbasovUPEntities();
        public static Users CurrentUser { get; set; }
    }
}