# variable global

num3=0

def ingrese_Numero():

    print("ingrese un numero")
    numero=int(input())
    return numero

def main():

    global num6
    num1 = ingrese_Numero()
    num2 = ingrese_Numero()
    num3 = ingrese_Numero()
    num4 = ingrese_Numero()
    num5= ingrese_Numero()
    num6=(num1+num2+num3+num4+num5)/5

    print("la suma es:",num6);

main()