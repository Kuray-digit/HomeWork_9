using System;

namespace Program
{
    interface IFigure
    {
        void MoveHorizontal(int distance);
        void MoveVertical(int distance);

        void ChangeColor(string color);

        void Show();
        void Hide();
        bool IsVisible();
    }

    abstract class Figure : IFigure
    {
        protected string color;
        protected bool visible;

        public Figure(string color = "Белый", bool visible = true)
        {
            this.color = color;
            this.visible = visible;
        }

        public abstract void MoveHorizontal(int distance);
        public abstract void MoveVertical(int distance);

        public void ChangeColor(string color)
        {
            this.color = color;
        }

        public void Show()
        {
            visible = true;
        }

        public void Hide()
        {
            visible = false;
        }

        public bool IsVisible()
        {
            return visible;
        }

        public virtual void PrintInfo()
        {
            Console.WriteLine("Цвет: " + color);
            Console.WriteLine("Видимость: " + visible);
        }
    }

    class Point : Figure
    {
        protected int x;
        protected int y;

        public Point() : base()
        {
            x = 0;
            y = 0;
        }

        public Point(int x, int y, string color = "Белый",
                    bool visible = true) : base(color, visible)
        {
            this.x = x;
            this.y = y;
        }

        public override void MoveHorizontal(int distance)
        {
            x += distance;
        }

        public override void MoveVertical(int distance)
        {
            y += distance;
        }

        public override void PrintInfo()
        {
            Console.WriteLine("Тип фигуры: Точка");
            base.PrintInfo();
            Console.WriteLine("X: " + x);
            Console.WriteLine("Y: " + y);
        }
    }

    class Circle : Point
    {
        protected double radius;

        public Circle() : base()
        {
            radius = 1;
        }

        public Circle(int x, int y, double radius,
                     string color = "Белый", bool visible = true)
            : base(x, y, color, visible)
        {
            this.radius = radius;
        }

        public double Area()
        {
            return Math.PI * radius * radius;
        }

        public override void PrintInfo()
        {
            Console.WriteLine("Тип фигуры: Окружность");
            base.PrintInfo();
            Console.WriteLine("Радиус: " + radius);
            Console.WriteLine("Площадь: " + Area());
        }
    }

    class Rectangle : Point
    {
        protected double width;
        protected double height;

        public Rectangle() : base()
        {
            width = 1;
            height = 1;
        }

        public Rectangle(int x, int y, double width, double height,
                       string color = "Белый", bool visible = true)
            : base(x, y, color, visible)
        {
            this.width = width;
            this.height = height;
        }

        public double Area()
        {
            return width * height;
        }

        public override void PrintInfo()
        {
            Console.WriteLine("Тип фигуры: Прямоугольник");
            base.PrintInfo();
            Console.WriteLine("Ширина: " + width);
            Console.WriteLine("Высота: " + height);
            Console.WriteLine("Площадь: " + Area());
        }
    }

    class HomeWork9
    {
        static void Main()
        {
            Point point = new Point(2, 3, "Красный");

            Circle circle = new Circle(5, 5, 4, "Синий");

            Rectangle rectangle = new Rectangle(1, 2, 6, 4, "Зелёный");

            Console.WriteLine("\nТочка");
            point.PrintInfo();

            Console.WriteLine("\nОкружность");
            circle.PrintInfo();

            Console.WriteLine("\nПрямоугольник");
            rectangle.PrintInfo();

            point.MoveHorizontal(5);
            point.MoveVertical(2);

            circle.MoveHorizontal(-3);
            circle.MoveVertical(4);

            rectangle.MoveHorizontal(10);
            rectangle.MoveVertical(-2);

            point.ChangeColor("Жёлтый");
            circle.ChangeColor("Фиолетовый");
            rectangle.ChangeColor("Чёрный");

            circle.Hide();
            rectangle.Hide();

            Console.WriteLine("После изменений");

            Console.WriteLine("\n Точка");
            point.PrintInfo();

            Console.WriteLine("\nОкружность");
            circle.PrintInfo();

            Console.WriteLine("\nПрямоугольник");
            rectangle.PrintInfo();

            Console.WriteLine("\nПроверка видимости:");

            Console.WriteLine("Точка видима: " + point.IsVisible());
            Console.WriteLine("Окружность видима: " + circle.IsVisible());
            Console.WriteLine("Прямоугольник видим: " + rectangle.IsVisible());

            circle.Show();
            rectangle.Show();

            Console.WriteLine("\nПосле вызова Show():");
            Console.WriteLine("Окружность видима: " + circle.IsVisible());
            Console.WriteLine("Прямоугольник видим: " + rectangle.IsVisible());
        }
    }
}