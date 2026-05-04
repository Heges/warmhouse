# Project_template
# Задание 1. Анализ и планирование

### 1. Описание функциональности монолитного приложения

**Управление отоплением:**

- Пользователи могут добавлять новые сенсоры, обновлять, и удалять, и менять значение у сенсоров

**Мониторинг температуры:**

<!-- ensors.GET("/temperature/:location", h.GetTemperatureByLocation)-->
- Пользователи могут просматривать температуру

### 2. Анализ архитектуры монолитного приложения

Перечислите здесь основные особенности текущего приложения: какой язык программирования используется, какая база данных, как организовано взаимодействие между компонентами и так далее.
Это Go REST API приложение для управления датчиками умного дома, база данных PostgresSQL, взаимодействие организовано через API 
* GET /health
* GET /api/v1/sensors
* GET /api/v1/sensors/:id
* POST /api/v1/sensors
* PUT /api/v1/sensors/:id
* DELETE /api/v1/sensors/:id
* PATCH /api/v1/sensors/:id/value
* GET /api/v1/sensors/temperature/:location

* init.sql создает БД и таблицы

### 3. Определение доменов и границы контекстов

Текущий Bounded Context: Управление датчиками и показаниями

Домен: умный дом
поддомен: управление отоплением
	контекст: управление датчиками
поддомен: мониторинг температуры

### **4. Проблемы монолитного решения**

- Плохая мастшабируемость
- Высокая связанность между компонентами
- Высокий риск сбоев, сбой в одном месте приложения может привести к недоступности всего приложения.
- Сложнее развертывание, вечная пересборка всего приложения.
- Сложнее выделять новые функции в DDD? и разрабатывать их независимо?

Если вы считаете, что текущее решение не вызывает проблем, аргументируйте свою позицию.

### 5. Визуализация контекста системы — диаграмма С4

```markdown
[context\WarmHouse_Context](apps\diagrams\As-is\context\WarmHouse_Context.puml)
```

# Задание 2. Проектирование микросервисной архитектуры

**Диаграмма контекста (Context)**

```markdown
[WarmHouse_Context](apps\diagrams\To-be\context\WarmHouse_Context.puml)
```

**Диаграмма контейнеров (Containers)**

```markdown
[WarmHouse_Container](apps\diagrams\To-be\container\WarmHouse_Container.puml)
```

**Диаграмма компонентов (Components)**
Диаграмма Api Gateway для взаимодействия пользователя с системой
```markdown
[WarmHouse_ApiGateway_Component](apps\diagrams\To-be\component\WarmHouse_ApiGateway_Component.puml)
```
Диаграмма Device Gateway для взаимодействия девайсов с системой и партнерскими девайсами
```markdown
[WarmHouse_DeviceGateway_Component](apps\diagrams\To-be\component\WarmHouse_DeviceGateway_Component.puml)
```
Диаграмма одного микросервиса в разрезе, показывающий взаимодействие с ролевыми моделями и базовыми общими контекстами
```markdown
[WarmHouse_DeviceGateway_Component](apps\diagrams\To-be\component\WarmHouse_DeviceGateway_Component.puml)
```

**Диаграмма кода (Code)**

Диаграмма одного микросервиса в разрезе(Gate Control), данная code диаграмма показывает "базовый" Gate Control модель проверку прав и команды для ворот.
Ролевую модель тут не отражаю ибо она может распухнуть гораздо больше.
```markdown
[WarmHouse_GateControl_Code](apps\diagrams\To-be\code\WarmHouse_GateControl_Code.puml)
```

# Задание 3. Разработка ER-диаграммы

```markdown
[WarmHouse_ER](apps\diagrams\To-be\er\WarmHouse_ER.puml)
```

# Задание 4. Создание и документирование API

### 1. Тип API

Укажите, какой тип API вы будете использовать для взаимодействия микросервисов. Объясните своё решение.

### 2. Документация API

REST/OpenAPI
```markdown
[openapi](apps\api\openapi.yaml)
```

Kafka/AsyncAPI
```markdown
[asyncapi](apps\api\asyncapi.yaml)
```

# Задание 5. Работа с docker и docker-compose
http://localhost:8080 - monolith на go представленный яндекс
http://localhost:8081 - asp.net web api с сервисом рандомной температуры

http://localhost:8080/api/v1/sensors 
raw json
{
  "name": "Bedroom temperature",
  "type": "temperature",
  "location": "Bedroom",
  "value": 22.5,
  "unit": "C",
  "status": "active"
}
http://localhost:8080/api/v1/sensors/temperature/bedroom
result
{
    "description": "Temperature sensor 0 in bedroom",
    "location": "bedroom",
    "status": "online",
    "timestamp": "2026-05-02T12:23:08.1539062Z",
    "unit": "C",
    "value": 15.6
}