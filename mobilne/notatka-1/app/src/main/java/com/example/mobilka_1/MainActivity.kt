package com.example.mobilka_1

import android.os.Bundle
import android.view.View
import android.widget.ArrayAdapter
import android.widget.Button
import android.widget.EditText
import android.widget.ListView
import android.widget.Toast
import androidx.appcompat.app.AppCompatActivity
class MainActivity : AppCompatActivity() {
    private var etNoteInput: EditText? = null
    private var btnAddNote: Button? = null
    private var lvNotes: ListView? = null
    private var notesList: ArrayList<String?>? = null
    private var adapter: ArrayAdapter<String?>? = null

    override fun onCreate(savedInstanceState: Bundle?) {
        super.onCreate(savedInstanceState)
        setContentView(R.layout.activity_main)
        etNoteInput = findViewById<EditText?>(R.id.etNoteInput)
        btnAddNote = findViewById<Button?>(R.id.btnAddNote)
        lvNotes = findViewById<ListView?>(R.id.lvNotes)
        val list = ArrayList<String?>()
        list.add("Zakupy: chleb, masło, ser")
        list.add("do zrobienia: obiad")
        list.add("weekend kino")
        notesList = list
        adapter = ArrayAdapter<String?>(this, android.R.layout.simple_list_item_1, notesList!!)
        lvNotes!!.setAdapter(adapter)
        btnAddNote!!.setOnClickListener(object : View.OnClickListener {
            override fun onClick(v: View?) {
                val newNoteText = etNoteInput!!.getText().toString().trim { it <= ' ' }
                if (!newNoteText.isEmpty()) {
                    notesList!!.add(newNoteText)
                    adapter!!.notifyDataSetChanged()
                    etNoteInput!!.setText("")
                } else {
                    Toast.makeText(
                        this@MainActivity,
                        "Pole nie może być puste!",
                        Toast.LENGTH_SHORT
                    ).show()
                }
            }
        })
    }
}