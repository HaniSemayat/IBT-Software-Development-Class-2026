# Exercise 04 — CSV Repair

**Module:** 05 — Databases  
**Day:** 76 — Data Foundations  
**Project Context:** Addis Eats

## Objective

Identify errors in three CSV rows, correct them, and explain what a naive split-on-comma parser would produce.

## Row 1 — Kitfo

### Original

```csv
Kitfo, "Leb Leb",41000,Bole
```

### Problem

There is an unnecessary space before the opening quote. The field should be properly quoted without leading whitespace. The four columns represent SKU, name, unit price, and area.

### Corrected

```csv
Kitfo,"Leb Leb",41000,Bole
```

### Naive split-on-comma result

```text
["Kitfo", " \"Leb Leb\"", "41000", "Bole"]
```

A naive parser does not interpret CSV quoting rules. It simply splits at commas and leaves the whitespace and quotation marks in the field.

## Row 2 — Shiro

### Original

```csv
shiro,Shiro "no butter",18000,Piassa
```

### Problem

The double quotes inside the field are not correctly escaped. The field should be enclosed in double quotes, and its internal quotation marks should be doubled.

### Corrected

```csv
shiro,"Shiro ""no butter""",18000,Piassa
```

### Naive split-on-comma result

```text
["shiro", "Shiro \"no butter\"", "18000", "Piassa"]
```

A naive parser may appear to work for this particular row because there is no comma inside the name, but it does not correctly interpret CSV quoting and escaping rules.

## Row 3 — Tibs

### Original

```csv
tibs,Tibsspecial,28500,,Bole
```

### Problem

The fields are in the wrong order. The area `Bole` appears in the fifth column instead of the fourth, leaving the area column empty.

### Corrected

```csv
tibs,Tibs special,28500,Bole,
```

### Naive split-on-comma result

```text
["tibs", "Tibsspecial", "28500", "", "Bole"]
```

A naive parser preserves the empty fourth field but cannot determine that the area was placed in the wrong column.

## Conclusion

CSV fields containing commas must be quoted.

Double quotes inside quoted fields must be escaped by doubling them.

Empty fields represent empty strings, not automatically null values.

A proper CSV parser should be used instead of simply splitting each line on commas.