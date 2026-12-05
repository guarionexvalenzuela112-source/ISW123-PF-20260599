## 2026-12-04 · 4 h 26 min
- Hice: diseñe el modelo (Miembro, MiembroRegular, MiembroPremium, planes y precios)
- , cree el repositorio y el proyecto, y escribi el README
- 
- Problema:hoy tuve un problema con el repositorio, El repositorio local quedó separado del de GitHub y
- , además, el nombre del repositorio no coincidía con el que pide el enunciado.
- 
- Cómo lo resolví: borre la carpeta local y el repositorio y lo cree nuva vez con el nombre correcto, y luego subí el proyecto a GitHub.
- Commit: : "Proyecto Windows Forms inicial"

## 2026-12-05 · 1 h 30 min
- Hice: cree la clase MiembroRegular y  la clase miembroRegular y su método CalcularTotal
- 
- Problema: en cada clase tenia que calcular lo mismo y si luego se agregan un nuevo tipo de plan,
- tendría que realizar todo el codigo, lo cual no es eficiente.
- 
- Cómo lo resolví: creando el metodo CalcularTotal donde cada clase hereda ese metodo
- y solo hay que definir el precio de la mensualidad como constante asi cada clase calcula en base al precio de su mensualidad
- 
- Commit: creacion de la clase miembroPRIMIUM y de miembroRegular tambien cree el metodo calcularTotal