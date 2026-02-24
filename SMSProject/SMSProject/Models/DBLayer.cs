using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

public class DBLayer
{
    SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings["constr"].ConnectionString);
    //SqlConnection connection;
    SqlCommand command;

    //public DBLayer()
    //{
    //    connection = new SqlConnection(ConfigurationManager.ConnectionStrings["constr"].ConnectionString);
    //}

    //public DBLayer(string constr)
    //{
    //    connection = new SqlConnection(constr);
    //}

    public void InitializeCommand(string proc_name, params SqlParameter[] parameters)
    {
        command = new SqlCommand(proc_name, connection);
        command.CommandType = System.Data.CommandType.StoredProcedure;
        command.Parameters.AddRange(parameters);
    }

    //insert||Update||Delete//
    public int ExecuteDML(string proc_name, params SqlParameter[] parameters)
    {
        InitializeCommand(proc_name, parameters);
        connection.Open();
        int result=command.ExecuteNonQuery();
        connection.Close();
        return result;
    }

    //Select scalar 
    //public object ExecuteScaler(string proc_name, SqlParameter[] parameters)
    //{
    //    InitializeCommand(proc_name, parameters);

    //    connection.Open();
    //    object result = command.ExecuteScalar();
    //    connection.Close();
    //    return (result);

    //}

    //public object ExecuteScaler(string proc_name)
    //{
    //    command = new SqlCommand(proc_name, connection);
    //    command.CommandType = CommandType.StoredProcedure;
    //    connection.Open();
    //    object result = command.ExecuteScalar();
    //    connection.Close();
    //    return (result);

    //}

    //Execute select & store data in datatble
    //public DataTable ExecuteSelect(string proc_name, SqlParameter[] parameters)
    //{
    //    InitializeCommand(proc_name, parameters);
    //    SqlDataAdapter adapter = new SqlDataAdapter(command);
    //    DataTable table = new DataTable();
    //    adapter.Fill(table);
    //    return table;
    //}

    //public DataTable ExecuteSelect(string proc_name)
    //{
    //    command = new SqlCommand(proc_name, connection);
    //    command.CommandType = CommandType.StoredProcedure;
    //    SqlDataAdapter adapter = new SqlDataAdapter(command);
    //    DataTable table = new DataTable();
    //    adapter.Fill(table);
    //    return table;
    //}

    //SQL Reader 
    //Read the data from student table

    //public List<StudentModel> GetStudents(string proc_name, params SqlParameter[] parameters)
    //{
    //    InitializeCommand(proc_name, parameters);
    //    connection.Open();
    //    SqlDataReader dr = command.ExecuteReader();
    //    List<StudentModel> students = new List<StudentModel>();
    //    while (dr.Read())
    //    {
    //        StudentModel student = new StudentModel();
    //        student.name = dr["name"].ToString();
    //        student.emailid = dr["emailid"].ToString();
    //        student.high_qualification = dr["highQualification"] == DBNull.Value ? null : dr["highQualification"].ToString();
    //        student.gender = dr["gender"] == DBNull.Value ? null : dr["gender"].ToString();
    //        student.mobileno = Convert.ToInt64(dr["mobileno"].ToString());
    //        student.regdate = Convert.ToDateTime(dr["regdate"]);

    //        students.Add(student);

    //    }
    //    connection.Close();
    //    return students;
    //}

    //public List<StudentModel> GetStudents(string proc_name)
    //{
    //    command = new SqlCommand(proc_name, connection);
    //    command.CommandType = CommandType.StoredProcedure;

    //    connection.Open();
    //    SqlDataReader dr = command.ExecuteReader();
    //    List<StudentModel> students = new List<StudentModel>();
    //    while (dr.Read())
    //    {
    //        StudentModel student = new StudentModel();
    //        student.name = dr["name"].ToString();
    //        student.emailid = dr["emailid"].ToString();
    //        student.high_qualification = dr["high_qualifications"] == DBNull.Value ? null : dr["high_qualifications"].ToString();
    //        student.gender = dr["gender"] == DBNull.Value ? null : dr["gender"].ToString();
    //        student.mobileno = Convert.ToInt64(dr["mobileno"].ToString());
    //        student.regdate = Convert.ToDateTime(dr["regdate"]);

    //        students.Add(student);

    //    }
    //    connection.Close();
    //    return students;
    //}



}