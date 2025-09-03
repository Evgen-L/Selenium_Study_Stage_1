# Framework. Selenium WebDriver. Tools QA (Задача № 14449)

Проект автоматизированного тестирования интерфейса DemoQA с использованием написанного реймвкорка с Selenium WebDriver, NUnit, NLog.

## Описание

## Тесты покрывают ключевые сценарии на сайте DemoQA:

- Навигация по левому меню (включая раскрывающиеся секции)
- Работа с веб-таблицами (добавление, проверка, удаление записей)
- Управление окнами и вкладками
- Работа с алертами, фреймами и вложенными фреймами
- Формы ввода данных (регистрация пользователей)

## Фреймворк включает:

- Полное логирование действий в консоль и файл (с уровнями DEBUG, INFO, WARN, ERROR)
- Конфигурационный файл для настройки браузера, таймаутов и логирования
- Универсальные компоненты (BaseElement, BaseForm, и тд.)
- Хэлперы и утилиты (WaitHelper, LocatorsUtility и др.)
- Поддержку Data-Driven Testing (DDT) через TestCaseSource
- Интеграцию с JSON-данными для тестов и конфигурации

## Структура проекта
/TestFrameworkProject
├── 📂 Components
│   ├── BaseElement.cs
│   ├── BaseForm.cs
│   ├── Button.cs
│   ├── Container.cs
│   ├── Href.cs
│   ├── Label.cs
│   └── TextBox.cs
├── 📂 Driver
│   ├── 📂 DriverBuilders
│   │   ├── ChromeDriverBuilder.cs
│   │   ├── EdgeDriverBuilder.cs
│   │   ├── FirefoxDriverBuilder.cs
│   │   └── WebDriverBuilder.cs
│   ├── DriverFactory.cs
│   └── DriverManager.cs
├── 📂 Models
│   ├── Config.cs
│   ├── DriverConfig.cs
│   ├── DriverSettings.cs
│   ├── LoggingConfig.cs
│   └── TargetConfig.cs
├── 📂 Tests
│   └── BaseDemoQATest.cs
├── 📂 Utils
│   ├── 📂 BrowserUtils
│   │   ├── 📂 Facades
│   │   ├── 📂 Helpers
│   │   ├── Browser.cs
│   │   └── 📂 Scripts
│   │       └── scroll.js
│   ├── JSActions.cs
│   ├── JsonHelper.cs
│   ├── JSScriptHelper.cs
│   ├── LocatorsUtility.cs
│   ├── Logger.cs
│   ├── ProjectPathsUtility.cs
│   ├── RandomUtility.cs
│   └── WaitHelper.cs
├── ConfigManager.cs
├── Singleton.cs
├── 📂 ProjectDemoQA
│   ├── 📂 Models
│   │   ├── TestData.cs
│   │   └── User.cs
│   ├── 📂 Pages
│   │   ├── 📂 WebTables
│   │   ├── AlertPage.cs
│   │   ├── BrowserWindowsPage.cs
│   │   ├── ElementsSectionPage.cs
│   │   ├── FramePage.cs
│   │   ├── HomePage.cs
│   │   ├── LeftMenu.cs
│   │   ├── LinksPage.cs
│   │   ├── NestedFramesPage.cs
│   │   └── SimplePage.cs
│   ├── 📂 Tests
│   │   ├── 📂 Logs - В данную директорию записываются логи
│   │   ├── AlertsTest.cs
│   │   ├── FrameTest.cs
│   │   ├── HandlesTest.cs
│   │   └── WebTablesTest.cs
│   ├── TestDataManager.cs
│   └── 📂 Resources
│       ├── config.json
│       └── testdata.json
└── README.md    

## Установка

Клонируйте репозиторий:
git clone https://github.com/tquality-education-lvl1/e.liakishev.git
Откройте проект в JetBrains Rider.

Установите NuGet пакеты:
- Selenium.WebDriver
- Selenium.WebDriver.ChromeDriver
- NUnit
- NUnit.Analyzers
- NUnit3TestAdapter
- DoNetSeleniumExtras.WaitHelpers
- Selenium.Support

Откройте верхнюю панель Tools → NuGet → Show NuGet Tool Window

## Запуск тестов
Настройте config.json:

{
    "DriverConfig": {
        "Browser": "chrome",
        "DriverSettings": {
            "Maximize": true,
            "Incognito": true,
            "Timeout": 5,
            "Locale": "en-US",
            "HomeUrl": "https://demoqa.com/",
            "LoadStrategy": "Eager"
        }
    },
    "Logging": {
        "Console": {
            "Enabled": true,
            "MinLevel": "Info",
            "MaxLevel": "Error"
        },
        "File": {
            "Enabled": true,
            "MinLevel": "Debug",
            "MaxLevel": "Error"
        }
    }
}
## Запустите тесты:

Выберите нужный тест в Test Explorer или Unit Test Sessions

Нажмите ▶ (Play) на верхней панели Rider

При необходимости можно изменить настройки браузера и таймаутов через конфиг config.json.