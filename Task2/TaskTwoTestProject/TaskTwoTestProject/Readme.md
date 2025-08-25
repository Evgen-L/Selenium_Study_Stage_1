# Selenium WebDriver. Steam (Задача № 14361)

Проект автоматизированного тестирования интерфейса Steam с использованием Selenium WebDriver и NUnit.

## Описание

Тесты покрывают:
- Открытие страниц
- Поиск и фильтрацию игр на страницах Top Sellers
- Соответствия данных на карточке игры с её профилем (цена, название, дата релиза)
- Количество игроков по отношению к онлайну

## Структура проекта
/TaskTwoTestProject
│
├─ Core/ # Синглтон, FilterData, DriverManager, BrowserFactory, билдеры драйверов
├─ Data/ # JSON с тестовыми и конфигурационными файлами
├─ Models/ # Модели данных
├─ Pages/ # Страницы и их элементы
├─ SteamTests/ # NUnit тесты
├─ Utils/ # Вспомогательные классы
└─ README.md # Этот файл

## Установка

Клонируйте репозиторий:
git clone
Откройте проект в JetBrains Rider.

Установите NuGet пакеты:

Откройте верхнюю панель Tools → NuGet → Show NuGet Tool Window

Установите следующие пакеты:

- Selenium.WebDriver
- Selenium.WebDriver.ChromeDriver
- NUnit
- Newtonsoft.Json
- Selenium.Support
- SeleniumExtras.WaitHelpers
- SeleniumExtras.PageObjects

## Запуск тестов
Настройте DriverSettings.json (по желанию):

{
  "DriverSettings": {
    "Maximize": true,
    "Incognito": true,
    "Timeout": 5,
    "Locale": "en-US",
    "Browser": "chrome",
    "HomeUrl": "https://store.steampowered.com/"
  }
}
## Запустите тесты:

Выберите нужный тест в Test Explorer или Unit Test Sessions

Нажмите ▶ (Play) на верхней панели Rider

При необходимости можно изменить настройки браузера и таймаутов через конфиг DriverSettings.json.