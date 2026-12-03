package com.example.kosci_mobilka

import org.junit.Assert.assertEquals
import org.junit.Test

class DiceGameTest {

    @Test
    fun testRollWithNoRepeats() {
        val dice = intArrayOf(1, 2, 3, 4, 5)
        val score = DiceGameEvaluator.calculateRollScore(dice)
        assertEquals(0, score)
    }

    @Test
    fun testRollWithThreeThrees() {
        val dice = intArrayOf(3, 3, 3, 5, 2)
        val score = DiceGameEvaluator.calculateRollScore(dice)
        assertEquals(9, score)
    }

    @Test
    fun testRollWithPairsAndTriplets() {
        val dice = intArrayOf(1, 1, 6, 6, 6)
        val score = DiceGameEvaluator.calculateRollScore(dice)
        assertEquals(20, score)
    }

    @Test
    fun testRollAllSame() {
        val dice = intArrayOf(2, 2, 2, 2, 2)
        val score = DiceGameEvaluator.calculateRollScore(dice)
        assertEquals(10, score)
    }

    @Test
    fun testRollTwoPairs() {
        val dice = intArrayOf(4, 4, 5, 5, 1)
        val score = DiceGameEvaluator.calculateRollScore(dice)
        assertEquals(18, score)
    }
}