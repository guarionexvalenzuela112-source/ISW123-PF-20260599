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

## 2026-12-09 . 2 h 15 min
- Hice: Agregué FechaVencimiento y EstaVencida a Miembro.
Creé la interfaz IVencible y la apliqué a Miembro.
Implementé IComparable para ordenar miembros por vencimiento.
Creé RegistroMiembros, que guarda miembros y se puede recorrer con foreach (IEnumerable).
Creé la excepción propia SuscripcionVencidaException y el método RegistrarEntrada, que la lanza.
Agregué el evento EntradaRechazada.

- Problema:La propiedad Plan quedó duplicada en Miembro.
- 
- Cómo lo resolví: Borre la copia del final y deje la de arriba. El contador volvió a 0.
- Commit: Agrego vencimiento y EstaVencida a Miembro
Agrego la interfaz IVencible
Agrego IComparable a Miembro
Agrego RegistroMiembros con IEnumerable
Agrego SuscripcionVencidaException
Agrego RegistrarEntrada que lanza SuscripcionVencidaException
Agrego el evento EntradaRechazada

## 2026-12-10 · 2h 3min 
- Hice:Terminé RegistroAvisos, el primer suscriptor del evento EntradaRechazada.
Creé el record Pago.
Creé el Repositorio<T> genérico, con un método para filtrar mediante una expresión lambda, y lo probé con pagos desde el formulario.
Creé el atributo ColumnaAttribute y empecé a marcar las propiedades de Miembro con [Columna(...)].

- Problema: Al crear ColumnaAttribute, escribí [AttributeUsage(AttributeTargets.Property)] encima de la propiedad Titulo, dentro de la clase.
- 
- Cómo lo resolví: Al crear ColumnaAttribute, escribí [AttributeUsage(AttributeTargets.Property)] encima de la propiedad Titulo, dentro de la clase.
- 
- Commit: Agrego RegistroAvisos como suscriptor del evento
Agrego el record Pago
Agrego Repositorio genérico con filtro por lambda
Agrego el atributo Columna
Marco las propiedades de Miembro con [Columna]