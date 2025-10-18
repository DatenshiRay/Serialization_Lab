using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PointLib1;
using Point = PointLib1.Point;

namespace FormsApp
{
    [Serializable]
    public class Point3D:Point
    {
        // Свойство для координаты Z в 3D пространстве
        public int Z { get; set; }

        // Конструктор без параметров, вызывает базовый конструктор
        // и инициализирует Z случайным числом от 0 до 9
        public Point3D() : base()
        {
            Z = rnd.Next(10);
        }

        // Конструктор с параметрами x, y и z
        // Вызывает базовый конструктор с x и y, устанавливает Z
        public Point3D(int x, int y, int z) : base(x, y)
        {
            Z = z;
        }

        // Переопределение метода для вычисления метрики (расстояния) в 3D
        // Возвращает расстояние от начала координат до точки (X, Y, Z)
        public override double Metric()
        {
            return Math.Sqrt(X * X + Y * Y + Z * Z);
        }

        // Переопределение метода ToString для вывода координат точки в формате (X, Y, Z)
        public override string ToString()
        {
            return string.Format($"({X} , {Y}, {Z})");
        }

    }

}
