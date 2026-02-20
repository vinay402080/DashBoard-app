//using Microsoft.AspNetCore.Mvc.ViewFeatures;
//using System;

//namespace DashBoard_app.Test_use_less__not_related_to_project
//{
//    public static class MASHConstants
//    {
//        public const string NEW_OR_EXISTING_EVENT = "mash_neworexistingevent";
//        public const string MASH_ID_OF_ORIGINAL_SERVICE_REQUEST_ID = "mash_eventlookup";
//        public const string EVENT_START_DATE_TIME = "mash_eventdetailseventstartdate";
//        public const string CURRENT_EVENT_DATE = "mash_currenteventdate";
//        public const string EVENT_END_DATE_TIME = "mash_eventdetailseventenddateandtime";
//        public const string LAB_START_DATE_TIME = "mash_labstartdateandtime";
//        public const string MASH_EVENT_END_DATE_TIME = "mash_eventenddatetime";
//        public const string EMAIL_DEPLOYMENT_DATE = "mash_emaildeploymentdate";
//        public const string EMAIL_DEPLOYMENT_CURRENT_DATE_NOTIFICATION = "Email Deployment Date should be greater than current Date.";
//        public const string NOTIFY_DATE = "Date/Time should be greater than current Date.";
//        public const string NOTIFY_EVENT_END_DATE = "Event End Date should be greater than Event Start Date.";
//        public const string NOTIFY_EVENT_END_DATE_LAB_START_DATE = "Event End Time should be greater than Lab Start Time.";
//        public const string NOTIFY_EVENT_END_DATE_WITHIN_ONE_DAY = "Event End Date should be equal to Event Start Date.";
//        public const string NOTIFY_EVENT_END_DATE_WITHIN_ONE_DAY_SINGLE_TLE = "For Teams Live Event, Event End Date should be equal to Event Start Date when Joining Link Type is Single";
//        public const string NOTIFY_EVENT_START_DATE = "Event Start Date should be greater than or equal to ";
//        public const string NOTIFY_LAB_END_TIME = "Lab End Time should be greater than Lab Start Time.";
//        public const string NOTIFY_END_EVENT_START_DATE = "Set Event Start Date first.";
//        public const string NOTIFY_REGISTER_DATE = "Set Event End Date first.";
//        public const string NOTIFY_REGISTER_DATE_START_DATE = "Registration End Date should be before Event Start Date.";
//        public const string NOTIFY_REGISTER_DATE_END_DATE = "Registration End Date should be before Event End Date.";
//        public const string REGISTRATION_START_DATE = "mash_registrationstartdatetime";
//        public const string REGISTRATION_DATE_TIME = "mash_registrationenddatetime";
//        public const string REGISTRATION_NOTIFICATION = "Registration End Date/Time should be greater than Registration Start Date/Time";
//        public const string NOTIFY_REG_START_EVENT_START_CHECK = "Registration Start Date/Time should be before Event Start Date/Time.";
//        public const string NOTIFY_REG_START_EVENT_END_CHECK = "Registration Start Date/Time should be before Event End Date/Time.";
//        public const string NOTIFY_REG_END_REG_START_CHECK = "Registration End Date/Time should be after Registration Start Date/Time.";
//        public const string NOTIFY_REG_END_EVENT_END_CHECK = "Registration End Date/Time should be before Event End Date/Time.";
//        public const string ONE_DAY_ONE = "mash_day1session1";
//        public const string ONE_DAY_TWO = "mash_day1session2";
//        public const string TWO_DAY_ONE = "mash_day2session1";
//        public const string TWO_DAY_TWO = "mash_day2session2";
//        public const string SESSION_2_SHOULD_BE_GREATER_NOTIFICATION = "Session 2 Start Date/Time should be greater than Session 1 End Date/Time.";
//        public const string SET_SESSION_1_DATE_NOTIFICATION = "Set Session 1 End Date first.";
//        public const string ENTER_SAME_DATES_NOTIFICATION = "Please add same dates for Session 1 and Session 2.";
//        public const string SET_SESSION_1_DATE_FIRST_NOTIFICATION = "Set Session 1 Date first.";
//        public const string DATES_CAN_NOT_BE_SAME_NOTIFICATION = "Date of Session 1 and Session 2 cannot be same for 2 Day Format Option.";
//        public const string SESSION_END_DATE_SHOULD_GREATER_NOTIFICATION = "Session End Date/Time should be greater than Session Start Date/Time.";
//        public const string END_DATE_SAME_START_DATE_NOTIFICATION = "Session End Date should be same as Session Start Date.";
//        public const string TEAMS_PRIVACY_NOTE = "mash_teamsprivacynotes";
//        public const string PRIVACY_NOTE_NOTIFICATION = "Kindly acknowledge the privacy consent";
//        public const string EMAIL_FORMAT_MSG = "Kindly provide valid Email Address";
//        public const string ONE_DAY_FORMAT_OPTION = "OneDay"; // placeholder
//        public const string TWO_DAY_FORMAT_OPTION = "TwoDay"; // placeholder
//        public const string ONE_DAY_OR_TWO_DAY = "mash_onedayortwoday"; // assumed field name
//}

//public void ValidateSessionEndDate(Entity target, IPluginExecutionContext context, ITracingService tracer)
//        {
//            if (target.Contains("mash_startdate") && target.Contains("mash_enddate"))
//            {
//                DateTime startDate = target.GetAttributeValue<DateTime>("mash_startdate");
//                DateTime endDate = target.GetAttributeValue<DateTime>("mash_enddate");

//                if (startDate.Date == endDate.Date)
//                {
//                    if (endDate <= startDate)
//                    {
//                        throw new InvalidPluginExecutionException(MASHConstants.SESSION_END_DATE_SHOULD_GREATER_NOTIFICATION);
//                    }
//                }
//                else
//                {
//                    throw new InvalidPluginExecutionException(MASHConstants.END_DATE_SAME_START_DATE_NOTIFICATION);
//                }
//            }
//            else
//            {
//                throw new InvalidPluginExecutionException("Set Start Date first.");
//            }
//        }

//        public void ValidateSecondSessionDates(Entity target, ITracingService tracer)
//        {
//            if (!target.Contains(MASHConstants.ONE_DAY_ONE) || !target.Contains(MASHConstants.ONE_DAY_TWO))
//                return;

//            DateTime? session1Start = target.GetAttributeValue<DateTime?>(MASHConstants.ONE_DAY_ONE);
//            DateTime? session2Start = target.GetAttributeValue<DateTime?>(MASHConstants.ONE_DAY_TWO);

//            string dayFormat = target.GetAttributeValue<OptionSetValue>(MASHConstants.ONE_DAY_OR_TWO_DAY)?.Value.ToString();

//            if (dayFormat == MASHConstants.ONE_DAY_FORMAT_OPTION)
//            {
//                if (session1Start == null)
//                    throw new InvalidPluginExecutionException(MASHConstants.SET_SESSION_1_DATE_FIRST_NOTIFICATION);

//                if (session2Start == null || session1Start.Value.Date != session2Start.Value.Date)
//                    throw new InvalidPluginExecutionException(MASHConstants.ENTER_SAME_DATES_NOTIFICATION);

//                DateTime? session1End = target.GetAttributeValue<DateTime?>(MASHConstants.TWO_DAY_ONE);
//                if (session1End != null)
//                {
//                    if (session1End.Value >= session2Start.Value)
//                        throw new InvalidPluginExecutionException(MASHConstants.SESSION_2_SHOULD_BE_GREATER_NOTIFICATION);
//                }
//                else
//                {
//                    throw new InvalidPluginExecutionException(MASHConstants.SET_SESSION_1_DATE_NOTIFICATION);
//                }
//            }
//            else if (dayFormat == MASHConstants.TWO_DAY_FORMAT_OPTION)
//            {
//                DateTime? session1End = target.GetAttributeValue<DateTime?>(MASHConstants.TWO_DAY_ONE);
//                if (session1End == null)
//                    throw new InvalidPluginExecutionException(MASHConstants.SET_SESSION_1_DATE_NOTIFICATION);

//                if (session2Start != null && session1End.Value.Date >= session2Start.Value.Date)
//                    throw new InvalidPluginExecutionException(MASHConstants.DATES_CAN_NOT_BE_SAME_NOTIFICATION);
//            }
//        }
//        public void RegistrationStartAndEndDateValidation(FormContext formContext)
//        {
//            if (formContext != null)
//            {
//                var registrationStartDateVal = formContext.GetAttribute<DateTime?>(MASH.Constants.REGISTRATION_START_DATE);
//                var registrationStartDateUI = formContext.GetControl(MASH.Constants.REGISTRATION_START_DATE);
//                var registrationEndDateVal = formContext.GetAttribute<DateTime?>(MASH.Constants.REGISTRATION_DATE_TIME);
//                var registrationEndDateUI = formContext.GetControl(MASH.Constants.REGISTRATION_DATE_TIME);

//                if (registrationStartDateVal.HasValue && registrationEndDateVal.HasValue)
//                {
//                    var startDate = registrationStartDateVal.Value;
//                    var endDate = registrationEndDateVal.Value;
//                    var currentDate = DateTime.Now;

//                    // Check if the current date is greater than or equal to the start date
//                    if (currentDate >= startDate)
//                    {
//                        registrationStartDateUI.SetNotification(MASH.Constants.CURRENT_DATE_NOTIFICATION);
//                    }
//                    else
//                    {
//                        registrationStartDateUI.ClearNotification();
//                    }

//                    // Check if the start date is greater than or equal to the end date
//                    if (startDate >= endDate)
//                    {
//                        registrationEndDateUI.SetNotification(MASH.Constants.REGISTRATION_NOTIFICATION);
//                    }
//                    else
//                    {
//                        registrationEndDateUI.ClearNotification();
//                    }
//                }
//            }
//        }

//        public async Task RegistrationDateValidation(FormContext formContext, bool isSave)
//        {
//            if (formContext != null)
//            {
//                bool bLegacyOrNew = await MASH.CheckLegacyRecord(formContext);
//                if (bLegacyOrNew)
//                {
//                    var registrationStartDate = formContext.GetAttribute<DateTime?>(MASH.Constants.REGISTRATION_START_DATE);
//                    var registrationStartDateUI = formContext.GetControl(MASH.Constants.REGISTRATION_START_DATE);
//                    var registrationEndDate = formContext.GetAttribute<DateTime?>(MASH.Constants.REGISTRATION_DATE_TIME);
//                    var registrationEndDateUI = formContext.GetControl(MASH.Constants.REGISTRATION_DATE_TIME);
//                    var eventStartDate = formContext.GetAttribute<DateTime?>(MASH.Constants.EVENT_START_DATE_TIME);
//                    var eventEndDate = formContext.GetAttribute<DateTime?>(MASH.Constants.EVENT_END_DATE_TIME);

//                    DateTime? eventStartDateValue = eventStartDate?.Value;
//                    DateTime? eventEndDateValue = eventEndDate?.Value;

//                    if (eventStartDateValue.HasValue && eventEndDateValue.HasValue &&
//                        registrationStartDate.HasValue && registrationStartDateUI != null &&
//                        registrationEndDate.HasValue && registrationEndDateUI != null)
//                    {
//                        DateTime registrationStartDateSelected = registrationStartDate.Value;
//                        DateTime registrationEndDateSelected = registrationEndDate.Value;
//                        DateTime currentDate = DateTime.Now;

//                        registrationStartDateUI.ClearNotification();
//                        if (registrationStartDateSelected != null && registrationStartDateUI.Visible)
//                        {
//                            if (currentDate >= registrationStartDateSelected)
//                            {
//                                registrationStartDateUI.ClearNotification();
//                                registrationStartDateUI.SetNotification(MASH.Constants.NOTIFY_DATE);
//                                registrationStartDateUI.SetFocus();
//                                if (isSave)
//                                {
//                                    formContext.GetEventArgs().PreventDefault();
//                                }
//                            }
//                            else if (eventStartDateValue < registrationStartDateSelected)
//                            {
//                                registrationStartDateUI.SetNotification(MASH.Constants.NOTIFY_REG_START_EVENT_START_CHECK);
//                                registrationStartDateUI.SetFocus();
//                                if (isSave)
//                                {
//                                    formContext.GetEventArgs().PreventDefault();
//                                }
//                            }
//                            else if (eventEndDateValue < registrationStartDateSelected)
//                            {
//                                registrationStartDateUI.SetNotification(MASH.Constants.NOTIFY_REG_START_EVENT_END_CHECK);
//                                registrationStartDateUI.SetFocus();
//                                if (isSave)
//                                {
//                                    formContext.GetEventArgs().PreventDefault();
//                                }
//                            }
//                        }

//                        registrationEndDateUI.ClearNotification();
//                        if (registrationEndDateSelected != null && registrationEndDateUI.Visible)
//                        {
//                            // Check if Registration end date is before the Registration start date
//                            if (registrationStartDateSelected != null && registrationEndDateSelected <= registrationStartDateSelected)
//                            {
//                                registrationEndDateUI.SetNotification(MASH.Constants.NOTIFY_REG_END_REG_START_CHECK);
//                                registrationEndDateUI.SetFocus();
//                                if (isSave)
//                                {
//                                    formContext.GetEventArgs().PreventDefault();
//                                }
//                            }
//                            // Check if Registration end date is before today
//                            else if (currentDate >= registrationEndDateSelected)
//                            {
//                                registrationEndDateUI.SetNotification(MASH.Constants.NOTIFY_DATE);
//                                registrationEndDateUI.SetFocus();
//                                if (isSave)
//                                {
//                                    formContext.GetEventArgs().PreventDefault();
//                                }
//                            }
//                            // Check if Registration end date is after Event End date
//                            else if (eventEndDateValue < registrationEndDateSelected)
//                            {
//                                registrationEndDateUI.SetNotification(MASH.Constants.NOTIFY_REG_END_EVENT_END_CHECK);
//                                registrationEndDateUI.SetFocus();
//                                if (isSave)
//                                {
//                                    formContext.GetEventArgs().PreventDefault();
//                                }
//                            }
//                        }
//                    }
//                }
//            }
//        }



//        public async Task EndDateValidation(FormContext formContext, string startDateAttribute, string endDateAttribute, bool isSave)
//        {
//            if (formContext != null)
//            {
//                bool legacyOrNew = true;
//                legacyOrNew = await MASH.CheckLegacyRecord(formContext);  // Assuming CheckLegacyRecord is a method to check if the record is legacy or new.

//                if (formContext.GetControl(startDateAttribute) != null && formContext.GetControl(endDateAttribute) != null && legacyOrNew)
//                {
//                    var startDate = formContext.GetAttribute<DateTime?>(startDateAttribute);
//                    var endDate = formContext.GetAttribute<DateTime?>(endDateAttribute);
//                    var labStartDate = formContext.GetAttribute<DateTime?>(MASH.Constants.LAB_START_DATE_TIME);
//                    var labStartDateUI = formContext.GetControl(MASH.Constants.LAB_START_DATE_TIME);
//                    var eventEndDateUI = formContext.GetControl(MASH.Constants.EVENT_END_DATE_TIME);
//                    var eventPlatformVal = formContext.GetAttribute<OptionSetValue>(MASH.Constants.EVENT_PLATFORM);
//                    var eventPlatformValue = eventPlatformVal?.Value.ToString();
//                    var dayFormat = formContext.GetAttribute<OptionSetValue>(MASH.Constants.ONE_DAY_OR_TWO_DAY);
//                    var newOrExisting = formContext.GetAttribute<string>(MASH.Constants.NEW_OR_EXISTING_EVENT)?.ToLower();

//                    if (startDate != null && endDate != null &&
//                        formContext.GetControl(startDateAttribute).Visible && formContext.GetControl(endDateAttribute).Visible &&
//                        newOrExisting == MASH.Constants.NEW_OR_EXISTING_NEW.ToLower())
//                    {
//                        if (startDate.HasValue && endDate.HasValue)
//                        {
//                            var startDateValue = startDate.Value;
//                            var endDateValue = endDate.Value;

//                            bool isEqualDates = startDateValue.Date == endDateValue.Date;
//                            bool isSingleFlag = false;
//                            if (MASH.IsEMC && MASH.Constants.TEAMS.ToLower() == eventPlatformValue?.ToLower() &&
//                                formContext.GetAttribute<bool>(MASH.Constants.JOINING_LINK_TYPE))
//                            {
//                                var joiningLinkTypeVal = formContext.GetAttribute<bool>(MASH.Constants.JOINING_LINK_TYPE);
//                                if (joiningLinkTypeVal)
//                                {
//                                    isSingleFlag = true;
//                                }
//                            }

//                            if (endDateValue <= startDateValue)
//                            {
//                                formContext.GetControl(endDateAttribute).ClearNotification();
//                                if (eventEndDateUI != null && MASH.Constants.EVENT_START_DATE_TIME.ToLower() == startDateAttribute.ToLower() && !isSave)
//                                {
//                                    eventEndDateUI.SetNotification(MASH.Constants.NOTIFY_EVENT_END_DATE);
//                                    eventEndDateUI.SetFocus();
//                                }

//                                if (isSave)
//                                {
//                                    formContext.GetEventArgs().PreventDefault();
//                                }
//                            }
//                            else if (eventEndDateUI != null && MASH.Constants.EVENT_END_DATE_TIME == endDateAttribute && !isEqualDates &&
//                                     labStartDateUI != null && labStartDateUI.Visible && dayFormat != null &&
//                                     MASH.Constants.TWO_DAY_FORMAT_OPTION != dayFormat.Value.ToString())
//                            {
//                                eventEndDateUI.SetNotification(MASH.Constants.NOTIFY_EVENT_END_DATE_WITHIN_ONE_DAY);
//                                eventEndDateUI.SetFocus();
//                                if (isSave)
//                                {
//                                    formContext.GetEventArgs().PreventDefault();
//                                }
//                            }
//                            else
//                            {
//                                formContext.GetControl(endDateAttribute).ClearNotification();
//                            }

//                            if (isSingleFlag)
//                            {
//                                if (!isEqualDates)
//                                {
//                                    eventEndDateUI.SetNotification(MASH.Constants.NOTIFY_EVENT_END_DATE_WITHIN_ONE_DAY_SINGLE_TLE);
//                                }
//                                else
//                                {
//                                    eventEndDateUI.ClearNotification();
//                                }
//                            }

//                            if (eventEndDateUI != null && labStartDateUI != null && labStartDate.HasValue &&
//                                endDateValue < labStartDate.Value && MASH.Constants.EVENT_END_DATE_TIME == endDateAttribute)
//                            {
//                                eventEndDateUI.SetNotification(MASH.Constants.NOTIFY_EVENT_END_DATE_LAB_START_DATE);
//                                eventEndDateUI.SetFocus();
//                                if (isSave)
//                                {
//                                    formContext.GetEventArgs().PreventDefault();
//                                }
//                            }
//                        }
//                        else
//                        {
//                            formContext.GetControl(endDateAttribute).ClearNotification();
//                            MASH.RemoveAttributeValue(formContext, endDateAttribute);
//                            if (MASH.Constants.EVENT_START_DATE_TIME.ToLower() == startDateAttribute.ToLower() && !isSave)
//                            {
//                                eventEndDateUI.SetNotification(MASH.Constants.NOTIFY_END_EVENT_START_DATE);
//                                eventEndDateUI.SetFocus();
//                            }
//                        }
//                    }
//                }
//            }
//        }


//        public void CheckOtherON24Dates(FormContext formContext)
//        {
//            if (formContext != null)
//            {
//                var eventEndDate = formContext.GetAttribute<DateTime>(MASH.Constants.EVENT_END_DATE_TIME)?.Value;
//                var on24OnDemandStartDate = formContext.GetAttribute<DateTime>(MASH.Constants.ON24_ONDEMANDSTARDDATETIME)?.Value;
//                var on24OnDemandStartDateUI = formContext.GetControl(MASH.Constants.ON24_ONDEMANDSTARDDATETIME);
//                var eventTypeVal = formContext.GetAttribute<MASH.EventType>(MASH.Constants.EVENT_TYPE)?.Value;
//                if (eventTypeVal != null &&
//                    !(eventTypeVal.ToLower() == MASH.Constants.ISV.ToLower() ||
//                      eventTypeVal.ToLower() == MASH.Constants.MICROSOFT_ISV.ToLower() ||
//                      eventTypeVal.ToLower() == MASH.Constants.MICROSOFT_FOR_STARTUPS.ToLower() ||
//                      eventTypeVal.ToLower() == MASH.Constants.COPILOT_M365.ToLower()))
//                {
//                    if (eventEndDate.HasValue && on24OnDemandStartDate.HasValue)
//                    {
//                        // Clone the event end date to avoid modifying the original value
//                        DateTime minOn24StartDate = eventEndDate.Value.AddDays(1);
//                        DateTime enteredOnDemandDate = on24OnDemandStartDate.Value;

//                        if (enteredOnDemandDate < minOn24StartDate)
//                        {
//                            on24OnDemandStartDateUI?.SetNotification(MASH.Constants.ON24_END_DATE_MESSAGE);
//                            on24OnDemandStartDateUI?.SetFocus();
//                        }
//                        else
//                        {
//                            on24OnDemandStartDateUI?.ClearNotification();
//                        }
//                    }
//                }
//            }
//        }

//        public void CalculateOtherON24Dates(FormContext formContext)
//        {
//            if (formContext != null)
//            {
//                var eventEndDate = formContext.GetAttribute<DateTime>(MASH.Constants.EVENT_END_DATE_TIME)?.Value;
//                var on24OnDemandStartDate = formContext.GetAttribute<DateTime>(MASH.Constants.ON24_ONDEMANDSTARDDATETIME);
//                var on24OnDemandStartDateUI = formContext.GetControl(MASH.Constants.ON24_ONDEMANDSTARDDATETIME);

//                if (eventEndDate.HasValue)
//                {
//                    DateTime on24StartDate = eventEndDate.Value.AddDays(1);
//                    // Set the ON24 OnDemand Start Date field
//                    on24OnDemandStartDate?.SetValue(on24StartDate);
//                    on24OnDemandStartDateUI?.SetDisabled(false);
//                }
//            }
//        }

//        public async Task CalculateON24Dates(FormContext formContext)
//        {
//            if (formContext != null)
//            {
//                var eventStartDate = formContext.GetAttribute<DateTime>("mash_eventdetailseventenddateandtime")?.Value;
//                var eventTypeVal = formContext.GetAttribute<MASH.EventType>(MASH.Constants.EVENT_TYPE)?.Value;
//                var on24OnDemandStartDate = formContext.GetAttribute<DateTime>(MASH.Constants.ON24_ONDEMANDSTARDDATETIME);
//                var on24OnDemandStartDateUI = formContext.GetControl(MASH.Constants.ON24_ONDEMANDSTARDDATETIME);
//                var on24OnDemandEndDate = formContext.GetAttribute<DateTime>(MASH.Constants.ON24_ONDEMANDENDDATETIME);
//                var on24OnDemandEndDateUI = formContext.GetControl(MASH.Constants.ON24_ONDEMANDENDDATETIME);

//                if (eventStartDate.HasValue)
//                {
//                    DateTime on24StartDate = eventStartDate.Value.AddDays(1);
//                    // Set the ON24 OnDemand Start Date field
//                    on24OnDemandStartDate?.SetValue(on24StartDate);

//                    var programDuration = 90;
//                    if (eventTypeVal?.Name == MASH.Constants.COPILOT_M365)
//                    {
//                        programDuration = 60;
//                    }

//                    DateTime on24EndDate = on24StartDate.AddDays(programDuration);
//                    // Set the ON24 OnDemand End Date field
//                    on24OnDemandEndDate?.SetValue(on24EndDate);

//                    on24OnDemandStartDateUI?.SetDisabled(true);
//                    on24OnDemandEndDateUI?.SetDisabled(true);
//                }
//            }
//        }

//        public async Task DateValidation(FormContext formContext, string startDateField, bool isSave = false)
//        {
//            if (formContext != null)
//            {
//                bool legacyOrNew = await CheckLegacyRecord(formContext); // Assuming CheckLegacyRecord is implemented elsewhere
//                var startDateControl = formContext.GetControl(startDateField);
//                var startDate = formContext.GetAttribute<DateTime>(startDateField)?.Value;

//                var existingRequest = formContext.GetAttribute<string>(MASH.Constants.MASH_ID_OF_ORIGINAL_SERVICE_REQUEST_ID);
//                var newOrExistingEventVal = formContext.GetAttribute<MASH.EventType>(MASH.Constants.NEW_OR_EXISTING_EVENT);
//                var changeInExisting = formContext.GetAttribute<MASH.ChangeInExisting>(MASH.Constants.WOULD_YOU_CHANGE_EXISTING);
//                var eventStartDate = formContext.GetAttribute<DateTime>(MASH.Constants.EVENT_START_DATE_TIME)?.Value;

//                if (startDate.HasValue && startDateControl?.Visible == true && legacyOrNew)
//                {
//                    DateTime currentDate = DateTime.Now.Date;
//                    if (currentDate >= startDate.Value.Date)
//                    {
//                        startDateControl.ClearNotification();

//                        if (startDateField.ToLower() == MASH.Constants.EMAIL_DEPLOYMENT_DATE.ToLower())
//                        {
//                            startDateControl.SetNotification(MASH.Constants.EMAIL_DEPLOYMENT_CURRENT_DATE_NOTIFICATION);
//                        }
//                        else
//                        {
//                            startDateControl.SetNotification(MASH.Constants.NOTIFY_DATE);
//                        }

//                        if (isSave)
//                        {
//                            formContext.PreventSave();
//                        }
//                    }
//                    else
//                    {
//                        if (startDateField.ToLower() == MASH.Constants.EVENT_START_DATE_TIME.ToLower() &&
//                            existingRequest != null &&
//                            newOrExistingEventVal != null &&
//                            changeInExisting != null &&
//                            existingRequest.HasValue &&
//                        newOrExistingEventVal.HasValue &&
//                            MASH.SR_ACTIVESTAGE_INDEX < 2 &&
//                            newOrExistingEventVal.Value == 291130001 &&
//                            changeInExisting.HasValue &&
//                            (changeInExisting.Value.Contains(943130008) || changeInExisting.Value.Contains(943130000)) &&
//                            MASH.MinimumRequiredEventStartDate.Date < startDate.Value.Date)
//                        {
//                            startDateControl.ClearNotification();
//                            var notificationMessage = $"{MASH.Constants.NOTIFY_EVENT_START_DATE} {MASH.MinimumRequiredEventStartDate.ToShortDateString()}.";
//                            startDateControl.SetNotification(notificationMessage);

//                            if (isSave)
//                            {
//                                formContext.PreventSave();
//                            }
//                        }
//                        else if (startDateField.ToLower() == MASH.Constants.LAB_START_DATE_TIME.ToLower() &&
//                                 eventStartDate.HasValue &&
//                                 eventStartDate > startDate.Value)
//                        {
//                            startDateControl.ClearNotification();
//                            startDateControl.SetNotification(MASH.Constants.LAB_START_TIME_NOTIFICATION);

//                            if (isSave)
//                            {
//                                formContext.PreventSave();
//                            }
//                        }
//                        else if (startDateField.ToLower() == MASH.Constants.EMAIL_DEPLOYMENT_DATE.ToLower() &&
//                                 eventStartDate.HasValue &&
//                                 eventStartDate.Date < startDate.Value.Date)
//                        {
//                            startDateControl.ClearNotification();
//                            startDateControl.SetNotification(MASH.Constants.EMAIL_DEPLOYMENT_EVENT_DATE_NOTIFICATION);

//                            if (isSave)
//                            {
//                                formContext.PreventSave();
//                            }
//                        }
//                        else
//                        {
//                            startDateControl.ClearNotification();
//                            if (startDateField.ToLower() == MASH.Constants.EVENT_START_DATE_TIME.ToLower() && !isSave)
//                            {
//                                var labStartDateControl = formContext.GetControl(MASH.Constants.LAB_START_DATE_TIME);
//                                if (labStartDateControl?.Visible == false)
//                                {
//                                    RemoveAttributeValue(formContext, MASH.Constants.EVENT_END_DATE_TIME); // Assuming RemoveAttributeValue is implemented elsewhere
//                                }

//                                RemoveAttributeValue(formContext, MASH.Constants.EMAIL_DEPLOYMENT_DATE); // Assuming RemoveAttributeValue is implemented elsewhere
//                            }
//                        }
//                    }
//                }
//            }
//        }

//        public void OnChangeOfPrivacyConsent(FormContext formContext)
//        {
//            if (formContext != null)
//            {
//                var teamsPrivacyNoteAttr = formContext.GetAttribute<bool>(MASH.Constants.TEAMS_PRIVACY_NOTE);
//                var teamsPrivacyNoteUI = formContext.GetControl(MASH.Constants.TEAMS_PRIVACY_NOTE);

//                if (teamsPrivacyNoteAttr != null && teamsPrivacyNoteUI != null && teamsPrivacyNoteUI.Visible)
//                {
//                    if (teamsPrivacyNoteAttr.Value)
//                    {
//                        teamsPrivacyNoteUI.ClearNotification();
//                    }
//                    else
//                    {
//                        teamsPrivacyNoteUI.SetNotification(MASH.Constants.PRIVACY_NOTE_NOTIFICATION);
//                    }
//                }
//                else
//                {
//                    teamsPrivacyNoteUI?.ClearNotification();
//                }
//            }
//        }
//        public void ValidateEmail(FormContext formContext, string fieldName)
//        {
//            if (formContext != null && !string.IsNullOrEmpty(fieldName))
//            {
//                var mailFormat = new System.Text.RegularExpressions.Regex(@"^\w+([\\.-]?\w+)*@\w+([\\.-]?\w+)*(\.\w{2,5})+$");
//                var fieldAttr = formContext.GetAttribute<string>(fieldName);
//                var fieldCtrl = formContext.GetControl(fieldName);

//                if (fieldAttr != null && fieldCtrl != null && !string.IsNullOrEmpty(fieldAttr.Value) && !mailFormat.IsMatch(fieldAttr.Value))
//                {
//                    fieldCtrl.SetNotification(MASH.Constants.EMAIL_FORMAT_MSG);
//                }
//                else
//                {
//                    fieldCtrl.ClearNotification();
//                }
//            }
//        }

//        public async Task SessionDateValidation(FormContext formContext, string attribute, bool bIsSave = false)
//        {
//            if (formContext != null)
//            {
//                bool bLegacyOrNew = true;
//                bLegacyOrNew = await MASH.CheckLegacyRecord(formContext);  // Assuming CheckLegacyRecord is a method to check if the record is legacy or new.

//                if (formContext.GetControl(attribute) != null && formContext.GetControl(attribute).Visible && bLegacyOrNew)
//                {
//                    var sessionDate = formContext.GetAttribute<DateTime?>(attribute).Value;
//                    var currentDate = DateTime.Now;

//                    if (sessionDate != null)
//                    {
//                        if (currentDate > sessionDate)
//                        {
//                            formContext.GetControl(attribute).ClearNotification();
//                            formContext.GetControl(attribute).SetNotification(MASH.Constants.NOTIFY_DATE);

//                            if (bIsSave)
//                            {
//                                formContext.GetEventArgs().PreventDefault();  // Prevent save if condition is met
//                            }
//                        }
//                        else
//                        {
//                            formContext.GetControl(attribute).ClearNotification();

//                            if (!bIsSave)
//                            {
//                                // Perform attribute removal logic
//                                switch (attribute.ToLower())
//                                {
//                                    case MASH.Constants.ONE_DAY_ONE.ToLower():
//                                        MASH.RemoveAttributeValue(formContext, MASH.Constants.ONE_DAY_TWO);
//                                        MASH.RemoveAttributeValue(formContext, MASH.Constants.TWO_DAY_ONE);
//                                        MASH.RemoveAttributeValue(formContext, MASH.Constants.TWO_DAY_TWO);
//                                        break;
//                                    case MASH.Constants.ONE_DAY_TWO.ToLower():
//                                        MASH.RemoveAttributeValue(formContext, MASH.Constants.TWO_DAY_TWO);
//                                        break;
//                                    case MASH.Constants.TWO_DAY_ONE.ToLower():
//                                        MASH.RemoveAttributeValue(formContext, MASH.Constants.ONE_DAY_TWO);
//                                        MASH.RemoveAttributeValue(formContext, MASH.Constants.TWO_DAY_TWO);
//                                        break;
//                                    default:
//                                        break;
//                                }
//                            }
//                        }
//                    }
//                    else
//                    {
//                        formContext.GetControl(attribute).ClearNotification();

//                        if (!bIsSave)
//                        {
//                            // Perform attribute removal logic
//                            switch (attribute.ToLower())
//                            {
//                                case MASH.Constants.ONE_DAY_ONE.ToLower():
//                                    MASH.RemoveAttributeValue(formContext, MASH.Constants.ONE_DAY_TWO);
//                                    MASH.RemoveAttributeValue(formContext, MASH.Constants.TWO_DAY_ONE);
//                                    MASH.RemoveAttributeValue(formContext, MASH.Constants.TWO_DAY_TWO);
//                                    break;
//                                case MASH.Constants.ONE_DAY_TWO.ToLower():
//                                    MASH.RemoveAttributeValue(formContext, MASH.Constants.TWO_DAY_TWO);
//                                    break;
//                                case MASH.Constants.TWO_DAY_ONE.ToLower():
//                                    MASH.RemoveAttributeValue(formContext, MASH.Constants.ONE_DAY_TWO);
//                                    MASH.RemoveAttributeValue(formContext, MASH.Constants.TWO_DAY_TWO);
//                                    break;
//                                default:
//                                    break;
//                            }
//                        }
//                    }
//                }
//            }
//        }


//    }
