
def ingrese_Numero():

    print("ingrese un numero")
    numero=int(input())
    return numero

def main():

    global num6
    num1 = ingrese_Numero()
    num2 = ingrese_Numero()
    if num1>num2:
        print("el mayor de los dos es:",num1)

    elif num2>num1:
        print(" el mayor de los dos es:",num2)

main()