"""
    'DocString'
    Diseñe un programa que imprima y sume la siguiente serie: 3, 10, 17, 24, 31, ..., 94
"""

suma = 0    # El acumulador debe inicializarse en 0
can = 0     # El contador debe inicializarse en 0
for i in range(3, 95, 7):
    print(i)
    suma += i
    can = can + 1   # El operador ++ no es reconocido por el intérprete de Python

print(f"Suma: {suma}")
print(f"Cantidad: {can}")
