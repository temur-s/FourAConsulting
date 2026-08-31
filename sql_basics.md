# SQL: Базовые знания

## Задание на знание SELECT ... JOIN

### Исходные данные

Даны две таблицы:
* **T1** (`ID` INT, `Text1` VARCHAR, `Text2` VARCHAR, ...)
* **T2** (`ID` INT, `Text1` VARCHAR, `Text2` VARCHAR, ...)

---

#### 1. Вывести все поля из обеих таблиц при условии, что ID обеих таблиц совпадают
SELECT 
    t1.*, 
    t2.*
FROM T1 as t1
INNER JOIN T2 as t2 
    ON t1.ID = t2.ID;

#### 2. Вывести все поля из обеих таблиц, вывести все записи из T1 и только имеющиеся в T2
SELECT 
    t1.*, 
    t2.*
FROM T1 as t1
LEFT JOIN T2 as t2 
    ON t1.ID = t2.ID;

#### 3. Вывести все записи из T1, при условии, что таких ID нет в T2
SELECT 
    t1.*
FROM T1 as t1
LEFT JOIN T2 as t2 
    ON t1.ID = t2.ID
WHERE t2.ID IS NULL;
