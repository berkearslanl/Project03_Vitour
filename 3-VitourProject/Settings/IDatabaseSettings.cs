namespace _3_VitourProject.Settings
{
    public interface IDatabaseSettings
    {
        public string ConnectionString { get; set; }
        public string DatabaseName { get; set; }
        public string TourCollectionName { get; set; }//entitiyler mongodb'de collection olarak tutulur
        public string CategoryCollectionName { get; set; }
        public string ReviewCollectionName { get; set; }
        public string GalleryCollectionName { get; set; }
        public string TourPlanCollectionName { get; set; }
        public string ReservationCollectionName { get; set; }

    }
}
