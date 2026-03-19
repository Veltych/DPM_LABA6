using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DOOOKKKKIIIIII
{
    // Интерфейс для всех отрисовываемых элементов
    //Организовать отложенную загрузку и кэширование ресурсоёмких 
    //объектов(изображения высокого разрешения) с помощью паттерна Proxy.
    public interface IDrawable
    {
        void Draw();
    }
    // Интерфейс для графических объектов (изображений)
    public interface IImage : IDrawable
    {
        int GetWidth();
        int GetHeight();
    }
    // Реальный объект (тяжёлое изображение)
    public class HighResolutionImage : IImage
    {
        private string _filename;
        private int _width;
        private int _height;
        public HighResolutionImage(string filename)
        {
            _filename = filename;
            Console.Write($"Загрузка {_filename}... ");
            LoadFromDisk();
        }
        private void LoadFromDisk()
        {
            // Имитация долгой загрузки
            Thread.Sleep(1000);
            _width = 1920;
            _height = 1080;
            Console.WriteLine($"загружено ({_width}x{_height})");
        }
        public void Draw()
        {
            Console.WriteLine($"Отрисовка изображения {_filename}");
        }
        public int GetWidth()
        {
            return _width;
        }
        public int GetHeight()
        {
            return _height;
        }
    }
    // Proxy (заместитель)
    public class ImageProxy : IImage
    {
        private string _filename;
        private HighResolutionImage _realImage;
        public ImageProxy(string filename)
        {
            _filename = filename;
            Console.WriteLine($"Создан proxy для {_filename}");
        }
        private void EnsureLoaded()
        {
            string filename;
            //ПРОВЕРИТЬ, СОЗДАН ЛИ _realImage. ЕСЛИ НЕТ, ТО СОЗДАТЬ
            if ( _realImage == null )
            {
                _realImage = new HighResolutionImage( _filename );
            }
        }
        public void Draw()
        {
            EnsureLoaded();
            _realImage.Draw();
            //Обратиться к соответствующему методу realImage.
        }
        public int GetWidth()
        {
            EnsureLoaded();
            return _realImage.GetWidth();
            //Обратиться к соответствующему методу realImage.
        }
        public int GetHeight()
        {
            EnsureLoaded();
            return _realImage.GetHeight();
            //Обратиться к соответствующему методу realImage.
        }
    }
}
