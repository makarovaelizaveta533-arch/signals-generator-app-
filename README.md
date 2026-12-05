# signals-generator-app

WPF-приложение для генерации, отображения и обработки сигналов.

## Состав репозитория

| Проект | Назначение |
|---|---|
| `SignalGenerator.App` | WPF-приложение на .NET Framework 4.8 |

Используемая версия ScottPlot: **ScottPlot.WPF 5.1.59**.

## Связанные репозитории

Библиотека обработки сигналов: https://github.com/makarovaelizaveta533-arch/signals-core

Оба репозитория клонируются в один родительский каталог, рядом друг с другом:

```
D:\<рабочий каталог>\
├── signals-core\
└── signals-generator-app-\
```

Решение `SignalGenerator.sln` ссылается на проект библиотеки по относительному пути `..\signals-core\SignalProcessing.Core\`, поэтому имена каталогов и их взаимное расположение изменять нельзя.
