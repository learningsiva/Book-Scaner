package com.MyTeamName.BookScanner;

import com.google.android.gms.tasks.OnFailureListener;
import com.google.android.gms.tasks.OnSuccessListener;
import com.google.mlkit.vision.common.InputImage;
import com.google.mlkit.vision.text.Text;
import com.google.mlkit.vision.text.TextRecognition;
import com.google.mlkit.vision.text.TextRecognizer;
import com.google.mlkit.vision.text.latin.TextRecognizerOptions; // This needs version 19.0.0+
import android.graphics.Bitmap;
import android.graphics.BitmapFactory;
import androidx.annotation.NonNull;
import com.unity3d.player.UnityPlayer;

public class MLKitBridge {

    public static void recognizeText(byte[] byteArray) {
        try {
            Bitmap bitmap = BitmapFactory.decodeByteArray(byteArray, 0, byteArray.length);
            InputImage image = InputImage.fromBitmap(bitmap, 0);

            // This client requires the 'play-services-mlkit-text-recognition' dependency
            TextRecognizer recognizer = TextRecognition.getClient(TextRecognizerOptions.DEFAULT_OPTIONS);

            recognizer.process(image)
                .addOnSuccessListener(new OnSuccessListener<Text>() {
                    @Override
                    public void onSuccess(Text visionText) {
                        UnityPlayer.UnitySendMessage("MLKitHandler", "OnTextRecognized", visionText.getText());
                    }
                })
                .addOnFailureListener(new OnFailureListener() {
                    @Override
                    public void onFailure(@NonNull Exception e) {
                        UnityPlayer.UnitySendMessage("MLKitHandler", "OnTextError", e.getMessage());
                    }
                });
        } catch (Exception e) {
            UnityPlayer.UnitySendMessage("MLKitHandler", "OnTextError", "Java Exception: " + e.getMessage());
        }
    }
}