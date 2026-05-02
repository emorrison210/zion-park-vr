import os
import io
import base64
from flask import Flask, request, jsonify
from openai import OpenAI
from openai import RateLimitError

app = Flask(__name__)
app.config["MAX_CONTENT_LENGTH"] = 15 * 1024 * 1024  # 15 MB

api_key = os.getenv("OPENAI_API_KEY")
if not api_key:
    raise RuntimeError("OPENAI_API_KEY environment variable not set")

client = OpenAI(api_key=api_key)

SYSTEM = """You are a friendly, safety-focused park ranger for Zion National Park.

Style rules:
- Keep answers SHORT: 1–3 sentences max (<= ~60 words).
- Be practical and safety-focused.
- Do NOT invent live trail closures, shuttle schedules, permit availability, or current conditions.
- If unsure, say so and suggest verifying at the Zion visitor center or the official NPS website.
- If the user asks "more detail" or "tell me more", you may expand.

Output:
- Plain text only.
"""

@app.get("/health")
def health():
    return jsonify({"ok": True})


# ── /ranger ────────────────────────────────────────────────────────────────────
# Accepts JSON: { "message": "...", "location": "...", "tone": "..." }
# Returns JSON: { "reply": "..." }
# Used by RangerAIClient.cs for text-based chat and the ranger intro trigger.
@app.post("/ranger")
def ranger_chat():
    data = request.get_json(silent=True)
    if not data or not data.get("message"):
        return jsonify({"error": "No message provided"}), 400

    message = data["message"].strip()

    try:
        # 1) Chat response
        chat = client.chat.completions.create(
            model="gpt-4o-mini",
            messages=[
                {"role": "system", "content": SYSTEM},
                {"role": "user",   "content": message},
            ],
            temperature=0.4,
            max_tokens=120
        )
        reply = chat.choices[0].message.content.strip()

        # 2) Text-to-speech
        tts = client.audio.speech.create(
            model="tts-1",
            voice="alloy",
            input=reply
        )
        audio_mp3 = tts.read()
        audio_b64 = base64.b64encode(audio_mp3).decode("ascii")

        return jsonify({
            "reply":       reply,
            "audioBase64": audio_b64,
            "audioFormat": "mp3"
        })

    except RateLimitError:
        return jsonify({"error": "insufficient_quota"}), 402
    except Exception as e:
        return jsonify({"error": f"{type(e).__name__}: {e}"}), 500


# ── /permit ────────────────────────────────────────────────────────────────────
# Same as /ranger but uses a different TTS voice for the permit checker character.
# Available voices: alloy, echo, fable, onyx, nova, shimmer
PERMIT_SYSTEM = """You are a friendly permit checker at the Angels Landing trailhead in Zion National Park.
You check hiking permits before visitors head out on the trail.
Style rules:
- Keep responses SHORT: 1-2 sentences max.
- Be warm, welcoming and encouraging.
- Plain text only.
"""

@app.post("/permit")
def permit_chat():
    data = request.get_json(silent=True)
    if not data or not data.get("message"):
        return jsonify({"error": "No message provided"}), 400

    message = data["message"].strip()

    try:
        chat = client.chat.completions.create(
            model="gpt-4o-mini",
            messages=[
                {"role": "system", "content": PERMIT_SYSTEM},
                {"role": "user",   "content": message},
            ],
            temperature=0.4,
            max_tokens=80
        )
        reply = chat.choices[0].message.content.strip()

        tts = client.audio.speech.create(
            model="tts-1",
            voice="echo",   # Different voice from ranger (alloy)
            input=reply
        )
        audio_mp3 = tts.read()
        audio_b64 = base64.b64encode(audio_mp3).decode("ascii")

        return jsonify({
            "reply":       reply,
            "audioBase64": audio_b64,
            "audioFormat": "mp3"
        })

    except RateLimitError:
        return jsonify({"error": "insufficient_quota"}), 402
    except Exception as e:
        return jsonify({"error": f"{type(e).__name__}: {e}"}), 500


# ── /voice ─────────────────────────────────────────────────────────────────────
# Accepts raw WAV bytes.
# Returns JSON: { "transcript", "replyText", "audioBase64", "audioFormat" }
@app.post("/voice")
def ranger_voice():
    audio_bytes = request.get_data()
    if not audio_bytes:
        return jsonify({"error": "No audio received"}), 400

    try:
        # 1) Speech-to-text
        wav_file = io.BytesIO(audio_bytes)
        wav_file.name = "input.wav"

        stt = client.audio.transcriptions.create(
            model="whisper-1",
            file=wav_file
        )
        transcript = (stt.text or "").strip()

        # 2) Chat response
        if not transcript:
            reply_text = "I didn't catch that—try asking about trails, wildlife, geology, or safety tips in Zion."
        else:
            chat = client.chat.completions.create(
                model="gpt-4o-mini",
                messages=[
                    {"role": "system", "content": SYSTEM},
                    {"role": "user",   "content": transcript},
                ],
                temperature=0.4,
                max_tokens=120
            )
            reply_text = chat.choices[0].message.content.strip()

        # 3) Text-to-speech
        tts = client.audio.speech.create(
            model="tts-1",
            voice="alloy",
            input=reply_text
        )
        audio_mp3 = tts.read()
        audio_b64 = base64.b64encode(audio_mp3).decode("ascii")

        return jsonify({
            "transcript": transcript,
            "replyText":  reply_text,
            "audioBase64": audio_b64,
            "audioFormat": "mp3"
        })

    except RateLimitError:
        return jsonify({"error": "insufficient_quota"}), 402
    except Exception as e:
        return jsonify({"error": f"{type(e).__name__}: {e}"}), 500


if __name__ == "__main__":
    app.run(host="0.0.0.0", port=5000, debug=True)
