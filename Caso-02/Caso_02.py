"""
    Diseñe un programa para generar la tabla de multiplicar, 
    según el número entero ingresado por el usuario
"""

factor = int(input("Ingrese un factor: "))
for i in range(1, 13):
    producto = factor * i;
    print(f"{i} * {factor} = {producto}")
