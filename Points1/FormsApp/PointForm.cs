using PointLib1;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text.Json;
using System.Xml.Serialization;
using YamlDotNet.Serialization;
using Point = PointLib1.Point;


namespace FormsApp
{
    public partial class PointForm : Form
    {
        // Массив точек, который будет хранить объекты Point и Point3D
        private Point[] points = null;
        // Конструктор формы
        public PointForm()
        {
            InitializeComponent(); // Инициализация компонентов формы
        }

        // Обработчик нажатия кнопки "Создать"
        private void btnCreate_Click(object sender, EventArgs e)
        {
            points = new Point[5];  // Создаём массив из 5 элементов

            var rnd = new Random(); // Объект для генерации случайных чисел

            // Заполняем массив случайными объектами Point или Point3D
            for (int i = 0; i < points.Length; i++)
                points[i] = rnd.Next(3) % 2 == 0 ? new Point() : new Point3D();

            // Устанавливаем источник данных для listBox для отображения точек
            listBox.DataSource = points;
        }

        // Обработчик нажатия кнопки "Сортировать"
        private void btnSort_Click(object sender, EventArgs e)
        {
            if (points == null) // Проверяем, есть ли данные для сортировки
                return;

            // Сортируем массив points по умолчанию (нужно реализовать IComparable в Point)
            Array.Sort(points);

            // Обновляем отображение в listBox, чтобы показать отсортированный массив
            listBox.DataSource = null;
            listBox.DataSource = points;
        }

        // Обработчик нажатия кнопки "Сериализовать"
        private void btnSerialize_Click(object sender, EventArgs e)
        {
            // Создаём диалог сохранения файла с фильтрами для форматов XML, JSON, YAML и собственного формата
            var dlg = new SaveFileDialog();
            dlg.Filter = "XML|*.xml|JSON|*.json|YAML|*.yaml|Custom|*.txt";

            // Если пользователь отменил сохранение, выходим из метода
            if (dlg.ShowDialog() != DialogResult.OK)
                return;

            // Открываем поток для записи в выбранный пользователем файл
            using (var fs =
                new FileStream(dlg.FileName, FileMode.Create, FileAccess.Write))
            {
                // Определяем действие в зависимости от расширения файла
                switch (Path.GetExtension(dlg.FileName))
                {
                    case ".xml":
                        // Создаём сериализатор для XML с учётом типа Point[] и наследника Point3D
                        var xf = new XmlSerializer(typeof(Point[]), new[] { typeof(Point3D) });
                        // Выполняем сериализацию массива points в файл
                        xf.Serialize(fs, points);
                        break;

                    case ".json":
                        // Настройки сериализации JSON с форматированным выводом для удобства чтения
                        JsonSerializerOptions jsonOptions = new()
                        {
                            WriteIndented = true // Для удобочитаемого формата
                        };

                        // Создаём список объектов для сериализации (например, копируем массив points в список object)
                        List<object> serializedPoints = [.. points];

                        // Сериализуем список в JSON через поток записи в файл
                        using (StreamWriter writer = new(fs))
                        {
                            JsonSerializer.Serialize(writer.BaseStream, serializedPoints, jsonOptions);
                        }
                        break;

                    case ".yaml":
                        // Создаём YAML-сериализатор (например, из библиотеки YamlDotNet)
                        Serializer yamlSerializer = new();
                        // Сериализуем points в YAML-формате, записывая в файл через StreamWriter
                        using (StreamWriter writer = new(fs))
                        {
                            yamlSerializer.Serialize(writer, points);
                        }
                        break;

                    case ".txt":
                        // Записываем данные в пользовательском текстовом формате
                        using (StreamWriter writer = new(fs))
                        {
                            foreach (Point point in points)
                            {
                                // Формируем строку с координатами X и Y
                                var item = ($"X: {point.X}, Y: {point.Y}");
                                // Если точка трёхмерная, добавляем координату Z
                                if (point is Point3D point3D)
                                {
                                    item += ($", Z: {point3D.Z}");
                                }
                                // Записываем строку в файл
                                writer.WriteLine(item);
                            }
                        }
                        break;

                    // Выводим сообщение об ошибке, если формат файла не поддерживается
                    default: _ = MessageBox.Show("Unsupported file format."); break;
                }
            }


        }

        private void btnDeserialize_Click(object sender, EventArgs e)
        {
            // Создаем диалоговое окно для выбора файла
            var dlg = new OpenFileDialog();
            // Устанавливаем фильтр для отображения файлов по расширениям
            dlg.Filter = "All|*.xml;*.json;*.yaml;*.txt|" +
                    "XML|*.xml|" +
                    "JSON|*.json|" +
                    "YAML|*.yaml|" +
                    "Custom|*.txt";

            // Если пользователь отменил выбор файла, выходим из метода
            if (dlg.ShowDialog() != DialogResult.OK)
                return;

            // Открываем выбранный файл для чтения
            using (var fs =
                new FileStream(dlg.FileName, FileMode.Open, FileAccess.Read))
            {
                // Определяем действия в зависимости от расширения файла
                switch (Path.GetExtension(dlg.FileName))
                {
                    case ".xml":
                        // Создаем XmlSerializer для массива Point с поддержкой Point3D
                        var xf = new XmlSerializer(typeof(Point[]), new[] { typeof(Point3D) });
                        // Десериализуем содержимое файла в массив точек
                        points = (Point[])xf.Deserialize(fs);
                        break;

                    case ".json":
                        // Открываем поток чтения из файла
                        using (StreamReader reader = new(fs))
                        {
                            // Считываем весь JSON в строку
                            string json = reader.ReadToEnd();
                            // Десериализуем JSON в массив JsonElement (элементы JSON)
                            JsonElement[]? jsonArray = JsonSerializer.Deserialize<JsonElement[]>(json);

                            // Создаем список для точек
                            List<Point> pointList = [];

                            // Проходим по каждому элементу JSON-массива
                            foreach (JsonElement element in jsonArray)
                            {
                                // Проверяем наличие свойств X и Y
                                if (element.TryGetProperty("X", out JsonElement x) && element.TryGetProperty("Y", out JsonElement y))
                                {
                                    // Проверяем наличие свойства Z для определения типа точки
                                    if (element.TryGetProperty("Z", out JsonElement z))
                                    {
                                        // Создаем и добавляем Point3D с координатами X, Y, Z
                                        pointList.Add(new Point3D
                                        {
                                            X = x.GetInt32(),
                                            Y = y.GetInt32(),
                                            Z = z.GetInt32()
                                        });
                                    }
                                    else
                                    {
                                        // Создаем и добавляем 2D-точку Point с координатами X и Y
                                        pointList.Add(new Point
                                        {
                                            X = x.GetInt32(),
                                            Y = y.GetInt32()
                                        });
                                    }
                                }
                            }

                            // Преобразуем список в массив и сохраняем в переменную points
                            points = [.. pointList];
                        }
                        break;

                    case ".yaml":
                        // Создаем десериализатор для YAML
                        Deserializer yamlDeserializer = new();
                        using (StreamReader reader = new(fs))
                        {
                            // Десериализуем YAML в список словарей (каждый словарь представляет точку с параметрами)
                            List<Dictionary<string, object>> dynamicPoints = yamlDeserializer.Deserialize<List<Dictionary<string, object>>>(reader);
                            // Преобразуем список динамических объектов в массив точек Point или Point3D
                            points = [.. dynamicPoints.Select(dp =>
                            {
                                // Проверяем, есть ли в словаре ключ "Z" для определения типа точки
                                return dp.TryGetValue("Z", out object? value)
                                    ? new Point3D
                                    {
                                        X = Convert.ToInt32(dp["X"]),
                                        Y = Convert.ToInt32(dp["Y"]),
                                        Z = Convert.ToInt32(value)
                                    }// Если Z есть, создаем Point3D
                                    : new Point
                                    {
                                        X = Convert.ToInt32(dp["X"]),
                                        Y = Convert.ToInt32(dp["Y"])
                                    };// Иначе создаем обычную 2D-точку
                            })];
                        }
                        break;

                    case ".txt":
                        using (StreamReader reader = new(fs))
                        {
                            // Считываем весь текст и делим на строки, удаляя пустые
                            string[] lines = reader.ReadToEnd().Split([Environment.NewLine], StringSplitOptions.RemoveEmptyEntries);
                            // Инициализируем список для хранения точек
                            List<Point> pointList = [];
                            // Проходим по каждой строке
                            for (int i = 0; i < lines.Length; i++)
                            {
                                // Делим строку на части по запятой (X: ..., Y: ..., (опционально Z: ...))
                                string[] coords = lines[i].Split([','], StringSplitOptions.RemoveEmptyEntries);
                                // Парсим значения X и Y из строки (отделяем по ":" и обрезаем пробелы)
                                var X = int.Parse(coords[0].Split(':')[1].Trim());
                                var Y = int.Parse(coords[1].Split(':')[1].Trim());
                                // Если есть Z, парсим и создаем Point3D, иначе создаем Point
                                if (coords.Length == 3)
                                {
                                    var Z = int.Parse(coords[2].Split(':')[1].Trim());
                                    pointList.Add(new Point3D(X, Y, Z));
                                }
                                else
                                {
                                    pointList.Add(new Point(X, Y));
                                }
                            }
                            // Преобразуем список в массив и сохраняем в points
                            points = [.. pointList];
                        }
                        break;

                    default: break;


                }
            }

            // Обновляем источник данных listBox
            listBox.DataSource = null;
            listBox.DataSource = points;


        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            // Очищаем список в listBox, сбрасывая источник данных
            listBox.DataSource = null;
        }
    }
}
