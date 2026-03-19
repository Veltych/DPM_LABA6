using DOOOKKKKIIIIII;

Console.WriteLine("Создание proxy объектов:");
IImage image1 = new ImageProxy("photo1.jpg");
IImage image2 = new ImageProxy("photo2.jpg");

Console.WriteLine("\nПолучение информации о размере (первое обращение):");
Console.WriteLine($"Ширина image1: {image1.GetWidth()}");

Console.WriteLine("\nОтрисовка изображений:");
image1.Draw();
image2.Draw();

Console.WriteLine("\nПовторная отрисовка (используется кэш):");
image1.Draw();
image2.Draw();


CharacterFactory factory = new CharacterFactory();

Character charic = factory.GetCharacter('a', "ariel666", 12);
//charic.setPos(666, 666) preispodnya
Character charon = factory.GetCharacter('b', "ariel666", 12);
Character charic2 = factory.GetCharacter('a', "ariel666", 12);

Console.WriteLine($"Oni ravny? {ReferenceEquals(charic, charon)}");
Console.WriteLine($"Oni ravny? {ReferenceEquals(charic, charic2)}");
Console.WriteLine($"Oni ravny? {ReferenceEquals(charic2, charon)}");


IRenderingEngine screenEngine = new ScreenRenderer();
IRenderingEngine printEngine = new PrintRenderer();

var screenRect = new Rectangle(10, 20, 100, 50, screenEngine);
var screenEllipse = new Ellipse(150, 200, 30, 40, screenEngine);
var screenLine = new Line(50, 60, 200, 300, screenEngine);

screenEngine.BeginRender();
screenRect.Draw();
screenEllipse.Draw();
screenLine.Draw();
screenEngine.EndRender();

screenRect.Move(5, 10);
screenEllipse.Move(-3, 7);
screenLine.Move(15, -5);

screenEngine.BeginRender();
screenRect.Draw();
screenEllipse.Draw();
screenLine.Draw();
screenEngine.EndRender();

var printRect = new Rectangle(10, 20, 100, 50, printEngine);
var printEllipse = new Ellipse(150, 200, 30, 40, printEngine);
var printLine = new Line(50, 60, 200, 300, printEngine);

printEngine.BeginRender();
printRect.Draw();
printEllipse.Draw();
printLine.Draw();
printEngine.EndRender();


var megaDecorated = new BorderDecorator(
    new ShadowDecorator(
        new TransparencyDecorator(
            new Rectangle(600, 600, 300, 200, screenEngine),
            30
        ),
        45
    ),
    8
);
Console.WriteLine("  three decores (border + shadow + transparency):");
megaDecorated.Draw();


