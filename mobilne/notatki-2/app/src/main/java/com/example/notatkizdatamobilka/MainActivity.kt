package com.example.notatkizdatamobilka

import android.R
import android.os.Bundle
import android.widget.ArrayAdapter
import android.widget.Toast
import androidx.activity.enableEdgeToEdge
import androidx.appcompat.app.AppCompatActivity
import androidx.core.view.ViewCompat
import androidx.core.view.WindowInsetsCompat
import com.example.notatkizdatamobilka.databinding.ActivityMainBinding

class MainActivity : AppCompatActivity() {

    private lateinit var binding: ActivityMainBinding
    private val notesList = arrayListOf("Zakupy: Kupić mleko i chleb")
    private lateinit var adapter: ArrayAdapter<String>

    override fun onCreate(savedInstanceState: Bundle?) {
        super.onCreate(savedInstanceState)
        enableEdgeToEdge()

        binding = ActivityMainBinding.inflate(layoutInflater)
        setContentView(binding.root)

        ViewCompat.setOnApplyWindowInsetsListener(binding.mainLayout) { v, insets ->
            val systemBars = insets.getInsets(WindowInsetsCompat.Type.systemBars())
            v.setPadding(systemBars.left, systemBars.top, systemBars.right, systemBars.bottom)
            insets
        }
        adapter = ArrayAdapter(this, R.layout.simple_list_item_1, notesList)
        binding.listViewNotes.adapter = adapter
        binding.buttonAdd.setOnClickListener {
            val title = binding.editTextTitle.text.toString().trim()
            val content = binding.editTextContent.text.toString().trim()

            if (title.isNotEmpty() || content.isNotEmpty()) {
                val formattedNote = when {
                    title.isNotEmpty() && content.isNotEmpty() -> "$title: $content"
                    title.isNotEmpty() -> title
                    else -> content
                }
                notesList.add(formattedNote)
                adapter.notifyDataSetChanged()
                binding.editTextTitle.text.clear()
                binding.editTextContent.text.clear()
            } else {
                Toast.makeText(this, "Wprowadź tytuł lub treść notatki!", Toast.LENGTH_SHORT).show()
            }
        }
    }
}
