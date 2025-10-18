
<Serializable> Public Class Point
    Implements IComparable

    ' Координата X точки
    Public Property X As Integer
    ' Координата Y точки
    Public Property Y As Integer

    ' Общий для всех экземпляров генератор случайных чисел
    Protected Shared rnd As New Random()

    ' Конструктор без параметров, инициализирует X и Y случайными значениями от 0 до 9
    Public Sub New()
        X = rnd.Next(10)
        Y = rnd.Next(10)
    End Sub

    ' Конструктор с параметрами, задаёт координаты X и Y явно
    Public Sub New(x As Integer, y As Integer)
        Me.X = x
        Me.Y = y
    End Sub

    ' Вычисляет расстояние от начала координат до точки (метрика),
    ' по формуле: sqrt(X² + Y²)
    Public Overridable Function Metric() As Double
        Metric = Math.Sqrt((X ^ 2 + Y ^ 2))
    End Function

    ' Возвращает строковое представление точки в формате "(X, Y)"
    Public Overrides Function ToString() As String
        Return String.Format("({0}, {1})", X, Y)
    End Function

    ' Сравнивает текущую точку с другой объектом типа Point по метрике
    ' Используется для сортировки и сравнения объектов
    Private Function CompareTo(obj As Object) As Integer Implements IComparable.CompareTo
        Dim p As Point = CType(obj, Point)
        ' Возвращает целое число: отрицательное если текущая меньше, положительное если больше, 0 - если равны
        Return Math.Sign(Metric() - p.Metric())
    End Function

End Class