using Lab4_Polyclinic.Entities; //сущности (Пациент)
using Lab4_Polyclinic.Repositories.Interfaces; // Интерфейс (правила, как работать с базой)

namespace Lab4_Polyclinic.Forms;

// --- КЛАСС: Окно карточки Пациента ---
// Зачем нужен: Это маленькое окошко, где мы вводим ФИО пациента и жмем "Сохранить".
// Оно не работает с базой напрямую, оно просит об этом "Репозиторий".
public partial class FormPatient : Form
{
    // --- ПЕРЕМЕННЫЕ ---
    // _repository - это наш "связной" с базой данных. Мы его сюда передаем.
    private readonly IPatientRepository _repository;

    // Id - это номер пациента. Если он 0, значит мы создаем НОВОГО. 
    // Если там число (например, 5), значит мы РЕДАКТИРУЕМ существующего.
    public int Id { get; set; } // (Я убрал слово private, как мы и говорили!)

    // --- КОНСТРУКТОР (запускается при открытии окна) ---
    public FormPatient(IPatientRepository repository)
    {
        InitializeComponent(); // Рисует кнопочки и поля на экране
        _repository = repository; // Запоминаем связного с базой
        
        // Говорим: "Когда нажмут кнопку Сохранить, запусти метод Save"
        buttonSave.Click += (_, _) => Save(); 
        
        // Говорим: "Когда окно откроется, запусти метод LoadCard (загрузи данные)"
        Load += (_, _) => LoadCard(); 
    }

    // --- МЕТОД: Загрузка данных в карточку ---
    // Зачем нужен: Если мы нажали "Редактировать", нам надо показать старые данные.
    private void LoadCard()
    {
        // Если Id == 0, значит это новый пациент, грузить нечего, выходим.
        if (Id == 0)
            return;

        // Идем в базу через репозиторий, находим пациента по Id и берем его ФИО.
        // И вставляем это ФИО в текстовое поле на экране.
        textBoxFullName.Text = _repository.ReadById(Id).FullName;
    }

    // --- МЕТОД: Сохранение ---
    // Зачем нужен: Берет текст из поля, проверяет и отправляет в базу.
    private void Save()
    {
        // Берем текст из поля и убираем лишние пробелы по краям
        var name = textBoxFullName.Text.Trim();
        
        // Если поле пустое - ругаемся и не сохраняем
        if (name.Length == 0)
        {
            MessageBox.Show("Введите ФИО пациента.");
            return;
        }

        // Создаем объект "Пациент" с нашими данными (Id и Имя)
        var patient = Patient.CreateEntity(Id, name);
        
        // Если Id == 0, значит это НОВЫЙ пациент - вызываем метод Create (Добавить)
        if (Id == 0)
            _repository.Create(patient);
        // Иначе мы РЕДАКТИРУЕМ старого - вызываем метод Update (Обновить)
        else
            _repository.Update(patient);

        // Говорим главному окну: "Успех! Обнови свой список"
        DialogResult = DialogResult.OK;
        // Закрываем эту карточку
        Close();
    }
}