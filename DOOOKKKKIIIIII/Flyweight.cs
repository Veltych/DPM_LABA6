using DOOOKKKKIIIIII;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace DOOOKKKKIIIIII
{
    public class Character  //flyweight
    {
        public char _symbol; // сам символ
        public string _font; // шрифт
        public int _fontSize; // размер шрифтра
        public int positionX; // положение по X
        public int positionY; // положение по Y
        public Character(char symbol, string font, int fontSize)
        {
            _symbol = symbol;     
            _font = font;          
            _fontSize = fontSize;  
        }

        public void setPos(int x, int y) 
        {
            positionX = x;
            positionY = y;
        }
    }

    public class CharacterFactory
    {
        private Dictionary<string, Character> _characters = new();
        public Character GetCharacter(char symbol, string font, int fontSize)
        {
            //формируем строковый ключ для поиска по словарю
            string key = $"{symbol}_{font}_{fontSize}";
            if (!_characters.ContainsKey(key))
            {
                _characters[key] = new Character(symbol, font, fontSize);
                Console.WriteLine($"Creating new character: {key}");
            }
            return _characters[key];
        }
        public int GetCount() => _characters.Count;
    }
}
