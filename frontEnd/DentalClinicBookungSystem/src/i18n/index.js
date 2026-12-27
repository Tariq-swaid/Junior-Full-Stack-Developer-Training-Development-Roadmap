import i18n from "i18next";
import { initReactI18next } from "react-i18next";
import ar from "./ar.json";
import en from "./en.json";

const LANG_STORAGE_KEY = "clinic_lang";
const savedLang = localStorage.getItem(LANG_STORAGE_KEY);
const initialLang = savedLang === "en" ? "en" : "ar";

i18n.use(initReactI18next).init({
  resources: {
    ar: { translation: ar },
    en: { translation: en },
  },
  lng: initialLang,
  fallbackLng: "en",
  interpolation: { escapeValue: false },
});

export function applyDocumentDirection(lang) {
  const isAr = lang === "ar";
  document.documentElement.lang = isAr ? "ar" : "en";
  document.documentElement.dir = isAr ? "rtl" : "ltr";
  localStorage.setItem(LANG_STORAGE_KEY, isAr ? "ar" : "en");
}

applyDocumentDirection(initialLang);

export default i18n;
