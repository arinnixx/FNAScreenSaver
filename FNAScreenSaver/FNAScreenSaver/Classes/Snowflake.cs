namespace FNAScreenSaver.Classes
{
    /// <summary>
    /// Класс с координатами, размером и скоростью снежинок
    /// </summary>
    public class Snowflake
    {
        /// <summary>
        /// Местоположение снежинки по X
        /// </summary>
        public int X { get; set; }

        /// <summary>
        /// Местоположение снежинки по Y
        /// </summary>
        public int Y { get; set; }

        /// <summary>
        /// Размер снежинки
        /// </summary>
        public int Size { get; set; }

        /// <summary>
        /// Скорость снежинки
        /// </summary>
        public int Speed { get; set; }
    }
}
