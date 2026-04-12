VentaExpress

Proyecto de ejemplo: VentaExpress

## Qué hice (calidad)
- Añadí logs con `ILogger` en `VentasController` para registrar acciones importantes: mostrar lista, agregar y eliminar productos.
- Añadí este `README.md` con instrucciones para ejecutar y capturar screenshots.
- Recomendación: crear una rama dedicada y un commit por cada cambio.

## Cómo ejecutar
1. Asegúrate de tener .NET 10 SDK instalado.
2. Restaurar paquetes y ejecutar la aplicación desde Visual Studio o con la terminal:

   ```powershell
   cd C:\Users\braya\OneDrive\Desktop\Proyecto_Final_2\VentaExpress-master
   dotnet restore
   dotnet run
   ```

3. Migraciones y esquema de base de datos

   Si añades o cambias propiedades en los modelos (por ejemplo `Descripcion` o `Categoria`), crea y aplica una migración:

   ```powershell
   dotnet tool install --global dotnet-ef    # si no tienes dotnet-ef
   dotnet ef migrations add NombreDeLaMigracion --project VentaExpress --startup-project VentaExpress
   dotnet ef database update --project VentaExpress --startup-project VentaExpress
   ```

   Si no quieres ejecutar migraciones ahora, he marcado temporalmente las nuevas propiedades con `NotMapped` para evitar errores SQL.

3. Abre https://localhost:5001 o la URL que muestre la app.

## Logs (ILogger)
- La configuración por defecto registra en consola. Las entradas que añadí en `VentasController` muestran:
  - Cuando se muestra la lista: cantidad de productos.
  - Al agregar: nombre, precio y cantidad.
  - Al eliminar: id y nombre del producto.

Si usas un proveedor de logs distinto (archivo, Application Insights, etc.), registra la salida de la consola o configura el proveedor apropiado en `Program.cs`.

## Screenshots
Guarda capturas en `docs/screenshots/`. Puedes añadir imágenes al repositorio y referenciarlas en este README.

Ejemplo:

```
docs/screenshots/ventas-index.png
```

Para agregar imágenes:

1. Crear la carpeta `docs/screenshots/` si no existe.
2. Copiar las imágenes dentro.
3. Añadir y commitear los archivos:

   ```powershell
   git add docs/screenshots/*.png
   git commit -m "Add screenshots for VentaExpress"
   ```

## Buenas prácticas de Git (una rama y commit por cambio)
Sigue este flujo para cada cambio importante:

```powershell
# crear una rama por feature o fix
git checkout -b feature/nombre-del-cambio
# trabajar y guardar cambios
git add -A
git commit -m "Descripción corta del cambio"
# cuando estés listo, pushearla
git push origin feature/nombre-del-cambio
```

## Qué más puedo hacer
Si quieres, puedo:
- Añadir logging a más controladores.
- Configurar un proveedor de logs en archivo.
- Generar ejemplos de commits separados por cada cambio que hemos hecho.

---

_Por GitHub Copilot_: si necesitas que haga el commit por ti en una rama nueva, dime y lo creo en tu repositorio local.