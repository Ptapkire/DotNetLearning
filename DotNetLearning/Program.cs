using DotNetLearning;

public class Program
{
    public static void Main(string[] args)
    {
        int rollNo = 12;
        Int16 age = 22;
        Int32 salary = 50000;

        long mobileNo = 2132435432;

        float percentage = 88.7f;
        double cgpa = 8.5;
        decimal totalFees = 21000.7m;

        string studentName = "Ramesh";
        char startingGrade = 'A';

        bool isProductActive = false;
        bool isActive = true;

        DateTime currentDate = DateTime.Now;

        var employee = "Chetan"; // var is treated like first whatever data(string) first place into variable the same data it will take.
        //employee = 121;  -- it will give the error - due to datatype is number.

        int[] rollNoList = new int[5] { 2, 5, 7, 3, 8 };
        rollNoList[0] = 44;

        string[] cityList =   { "Pune", "Mumbai", "baramati", "solapur" };

        Console.WriteLine("RollNo: " + rollNo);
        Console.WriteLine("Mobile No: " + mobileNo);
        Console.WriteLine("-----------------------------------------------------------------------------");


        // Multiple list of data store
        List<string> cityList1 = new List<string>();
        cityList1.Add("Pune");
        cityList1.Add("Mumbai");
        cityList1.Add("Solapur");
        cityList1.Add("Baramati");

        Console.WriteLine("Second Element: " + cityList1[1]); // 2 element -- Mumbai
        Console.WriteLine("-----------------------------------------------------------------------------");



        Student studObj = new Student();

        studObj.productName = "Laptop";
        Console.WriteLine("Product Name: " + studObj.productName);

        Student obj = new Student()
        {
            productCategory = "Electro",
            productName = "Laptop Lenovo",
            rollNo = 12,
            studentAge =1,
            studentName = "Priya"
        };

        Student obj2 = new()
        {
            productCategory = "Mobile",
            productName = "iphone 16",

        };
        var obj3 = new Student()
        {
            studentName = "Ramesh"
        };
        Console.WriteLine("-----------------------------------------------------------------------------");


        Employee empObj = new Employee();

        empObj.EmpFirstName = "Priya";
        empObj.EmpLastName = "Tapkire";
        empObj.EmpId = 6486;

        empObj.printFullName();

        var res = empObj.addTwoNum(12, 12);
        Console.WriteLine("Addition of Two Numbers: " + res);

        Console.WriteLine("Employee Id: " + empObj.empId());
        Console.WriteLine("-----------------------------------------------------------------------------");



        Product prodObj = new Product();
        prodObj.setProductDetails(121, "Laptop");

        var result = prodObj.getProductName();
        Console.WriteLine("Product Name : " + result);
        Console.WriteLine("-----------------------------------------------------------------------------");



        MathTeacher teacher = new MathTeacher();
        teacher.personId = 123;
        teacher.personName = "Sandip";
        teacher.subject = "Maths";

        
        teacher.printTeacherData();
        teacher.PersonDetails();

        teacher.addNumbers(12, 12);
        teacher.addNumbers(12, 12, 12);
        Console.WriteLine("-----------------------------------------------------------------------------");



        MobileCateggory catObj = new MobileCateggory();

        catObj.setCategory(12);
        catObj.categoryName = "Mobile";
        catObj.printDetails();
        Console.WriteLine("-----------------------------------------------------------------------------");


        PaytmPaymentMode payObj = new PaytmPaymentMode();
        payObj.paymentId = 44;
        payObj.printDetails();
        Console.WriteLine("-----------------------------------------------------------------------------");


        ListExample list = new ListExample();
        var isEven = list.checkEven(12);
        Console.WriteLine("Is Even: " + isEven);

        list.printCityList();
        list.printCategoryList();
        Console.WriteLine("-----------------------------------------------------------------------------");
    }
}