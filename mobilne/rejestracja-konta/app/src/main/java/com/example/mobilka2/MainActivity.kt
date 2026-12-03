package com.example.mobilka2

import android.os.Bundle
import androidx.appcompat.app.AppCompatActivity
import androidx.core.view.ViewCompat
import androidx.core.view.WindowInsetsCompat
import com.example.mobilka2.databinding.ActivityMainBinding

class MainActivity : AppCompatActivity() {
    private lateinit var binding: ActivityMainBinding

    override fun onCreate(savedInstanceState: Bundle?) {
        super.onCreate(savedInstanceState)

        binding = ActivityMainBinding.inflate(layoutInflater)
        setContentView(binding.root)

        ViewCompat.setOnApplyWindowInsetsListener(binding.main) { v, insets ->
            val systemBars = insets.getInsets(WindowInsetsCompat.Type.systemBars())
            v.setPadding(systemBars.left, systemBars.top, systemBars.right, systemBars.bottom)
            insets
        }
        binding.tvMessage.text = getString(R.string.initial_author_pesel)
        binding.btnSubmit.setOnClickListener {
            validateAndRegister()
        }
    }

    private fun validateAndRegister() {
        val email = binding.etEmail.text.toString().trim()
        val password = binding.etPassword.text.toString()
        val repeatPassword = binding.etRepeatPassword.text.toString()

        if (!email.contains("@")) {
            binding.tvMessage.text = getString(R.string.error_invalid_email)
        } else if (password != repeatPassword) {
            binding.tvMessage.text = getString(R.string.error_passwords_differ)
        } else {
            binding.tvMessage.text = getString(R.string.welcome_message, email)
        }
    }
}